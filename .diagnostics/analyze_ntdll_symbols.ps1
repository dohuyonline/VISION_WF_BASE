$ErrorActionPreference = 'Stop'

# 시스템 DLL과 공개 PDB의 파일 내용만 읽습니다. 프로세스에는 연결하지 않습니다.
$imageBytes = [IO.File]::ReadAllBytes('C:\Windows\System32\ntdll.dll')
$pdbBytes = [IO.File]::ReadAllBytes((Join-Path $PSScriptRoot 'ntdll_44294CBD55E8CD67B3D56B689F03152D1.pdb'))
function U16([byte[]]$data, [int]$offset) { [BitConverter]::ToUInt16($data, $offset) }
function U32([byte[]]$data, [int]$offset) { [BitConverter]::ToUInt32($data, $offset) }

$pe = U32 $imageBytes 60
$optional = $pe + 24
$sectionTable = $optional + (U16 $imageBytes ($pe + 20))
$sections = @()
for ($i = 0; $i -lt (U16 $imageBytes ($pe + 6)); $i++) {
    $offset = $sectionTable + 40 * $i
    $sections += [pscustomobject]@{
        Index = $i + 1
        Name = [Text.Encoding]::ASCII.GetString($imageBytes, $offset, 8).Trim([char]0)
        RVA = U32 $imageBytes ($offset + 12)
        Size = U32 $imageBytes ($offset + 8)
        Raw = U32 $imageBytes ($offset + 20)
    }
}

# MSF 스트림 디렉터리를 따라 PDB의 DBI 및 기호 레코드 스트림을 읽습니다.
$blockSize = U32 $pdbBytes 32
$directorySize = U32 $pdbBytes 44
$blockMap = U32 $pdbBytes 52
$directory = [byte[]]::new($directorySize)
for ($i = 0; $i -lt [Math]::Ceiling($directorySize / [double]$blockSize); $i++) {
    $page = U32 $pdbBytes ($blockMap * $blockSize + $i * 4)
    [Array]::Copy($pdbBytes, $page * $blockSize, $directory, $i * $blockSize,
        [Math]::Min($blockSize, $directorySize - $i * $blockSize))
}
$streamCount = U32 $directory 0
$streams = @()
$cursor = 4 + $streamCount * 4
for ($i = 0; $i -lt $streamCount; $i++) {
    $size = U32 $directory (4 + $i * 4)
    $pages = @()
    if ($size -ne [uint32]::MaxValue) {
        for ($j = 0; $j -lt [Math]::Ceiling($size / [double]$blockSize); $j++) {
            $pages += U32 $directory $cursor
            $cursor += 4
        }
    }
    $streams += [pscustomobject]@{Size = $size; Pages = $pages}
}
function ReadStream([int]$index) {
    $stream = $streams[$index]
    if ($stream.Size -eq [uint32]::MaxValue) { throw '빈 PDB 스트림입니다.' }
    $buffer = [byte[]]::new($stream.Size)
    for ($i = 0; $i -lt $stream.Pages.Count; $i++) {
        [Array]::Copy($pdbBytes, $stream.Pages[$i] * $blockSize, $buffer, $i * $blockSize,
            [Math]::Min($blockSize, $stream.Size - $i * $blockSize))
    }
    return ,$buffer
}

$info = ReadStream 1
$dbi = ReadStream 3
$symbolStream = U16 $dbi 20
$symbolBytes = ReadStream $symbolStream
$debugHeader = 64 + (U32 $dbi 24) + (U32 $dbi 28) + (U32 $dbi 32) +
    (U32 $dbi 36) + (U32 $dbi 40) + (U32 $dbi 52)
$debugHeaderSize = U32 $dbi 48
[pscustomobject]@{
    PdbGuid = [Guid]::new([byte[]]$info[12..27]).ToString('N').ToUpperInvariant()
    PdbAge = U32 $info 8
    DbiAge = U32 $dbi 8
    DbiFlags = U16 $dbi 56
    SymbolsStream = $symbolStream
    OmapToSourceStream = $(if ($debugHeaderSize -ge 8) { U16 $dbi ($debugHeader + 6) })
    OmapFromSourceStream = $(if ($debugHeaderSize -ge 10) { U16 $dbi ($debugHeader + 8) })
} | Format-List

$symbols = [Collections.Generic.List[object]]::new()
$cursor = 0
while ($cursor + 4 -le $symbolBytes.Length) {
    $length = U16 $symbolBytes $cursor
    $kind = U16 $symbolBytes ($cursor + 2)
    if ($length -lt 2 -or $cursor + $length + 2 -gt $symbolBytes.Length) { throw '잘못된 기호 레코드 길이입니다.' }
    if ($kind -eq 0x110e -and $length -ge 12) {
        $offset = U32 $symbolBytes ($cursor + 8)
        $segment = U16 $symbolBytes ($cursor + 12)
        if ($segment -gt 0 -and $segment -le $sections.Count) {
            $nameEnd = $cursor + 14
            while ($nameEnd -lt $cursor + $length + 2 -and $symbolBytes[$nameEnd] -ne 0) { $nameEnd++ }
            $name = [Text.Encoding]::UTF8.GetString($symbolBytes, $cursor + 14, $nameEnd - $cursor - 14)
            $symbols.Add([pscustomobject]@{Name = $name; RVA = $sections[$segment - 1].RVA + $offset})
        }
    }
    $cursor += $length + 2
}
$fault = [uint32]0x209cf
$faultSection = $sections | Where-Object { $fault -ge $_.RVA -and $fault -lt $_.RVA + $_.Size } | Select-Object -First 1
[pscustomobject]@{
    FaultInstructionRVA = '0x209cf'
    FileBytesAtFault = [BitConverter]::ToString($imageBytes, $faultSection.Raw + $fault - $faultSection.RVA, 24)
} | Format-List
$symbols | Where-Object { $_.RVA -ge 0x1e590 -and $_.RVA -le 0x21410 } |
    Sort-Object RVA | Select-Object Name, @{N='RVA';E={'0x{0:x}' -f $_.RVA}},
        @{N='FaultMinusSymbol';E={'0x{0:x}' -f ([long]$fault - $_.RVA)}} | Format-Table -AutoSize
