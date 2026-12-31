using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Drv.Util
{
    public class cSecurity
    {
        public enum eCryptoAction { Encrypt, Decrypt };

        public static void DES(string sInputFile, string sOutputFile, byte[] byteDESKey, byte[] byteDESIV, eCryptoAction Direction)
        {
            //암호화 할 파일 스트림
            FileStream fsInput = new FileStream(sInputFile, FileMode.Open, FileAccess.Read);

            //출력할 파일스트림
            FileStream fsOutput = new FileStream(sOutputFile, FileMode.OpenOrCreate, FileAccess.Write);
            fsOutput.SetLength(0);

            //암호화/암호 해독 프로세스 중 필요한 변수
            byte[] byteBuffer = new byte[4096];
            long nBytesProcessed = 0;
            long nFileLength = fsInput.Length;
            int iBytesInCurrentBlock;

            DESCryptoServiceProvider desProvider = new DESCryptoServiceProvider();
            CryptoStream csMyCryptoStream = null;
            string sDirection = "";

            // 암호화나 암호 해독을 위한 설정
            switch (Direction)
            {
                case (eCryptoAction.Encrypt):
                    csMyCryptoStream = new CryptoStream(fsOutput, desProvider.CreateEncryptor(byteDESKey, byteDESIV), CryptoStreamMode.Write);
                    sDirection = "DES 암호화";
                    break;
                case (eCryptoAction.Decrypt):
                    csMyCryptoStream = new CryptoStream(fsOutput, desProvider.CreateDecryptor(byteDESKey, byteDESIV), CryptoStreamMode.Write);
                    sDirection = "DES 암호 해독";
                    break;
            }

            System.Diagnostics.Debug.WriteLine(sDirection + " 시작...");


            try
            {

                //입력 파일에서 읽은 다음 암호화하거나 암호를 해독하고 출력 파일에 씀.
                do
                {
                    iBytesInCurrentBlock = fsInput.Read(byteBuffer, 0, 4096);
                    csMyCryptoStream.Write(byteBuffer, 0, iBytesInCurrentBlock);

                    nBytesProcessed += long.Parse(iBytesInCurrentBlock.ToString());
                    System.Diagnostics.Debug.WriteLine(sDirection + " 처리 중 - 처리된 바이트 - " + nBytesProcessed.ToString());
                } while (nBytesProcessed < nFileLength);

                System.Diagnostics.Debug.WriteLine("마침 " + sDirection + ". 처리된 총 바이트 - " + nBytesProcessed.ToString());
            }
            finally
            {
                csMyCryptoStream.Close();
                fsInput.Close();
                fsOutput.Close();
            }
        }

        public static void AES(string sInputFile, string sOutputFile, byte[] byteAESKey, byte[] byteAESIV, eCryptoAction Direction)
        {
            //파일 스트림을 만들어 입력 및 출력 파일을 처리
            FileStream fsInput = new FileStream(sInputFile, FileMode.Open, FileAccess.Read);
            FileStream fsOutput = new FileStream(sOutputFile, FileMode.OpenOrCreate, FileAccess.Write);
            fsOutput.SetLength(0);

            //암호화/암호 해독 프로세스 중 필요한 변수
            byte[] byteBuffer = new byte[4096];
            long nBytesProcessed = 0;
            long nFileLength = fsInput.Length;
            int iBytesInCurrentBlock;

            //-------------------
            RijndaelManaged RijndaelCipher = new RijndaelManaged();

            CryptoStream csMyCryptoStream = null;

            string sDirection = "";

            // 암호화나 암호 해독을 위한 설정
            switch (Direction)
            {
                case (eCryptoAction.Encrypt):
                    csMyCryptoStream = new CryptoStream(fsOutput, RijndaelCipher.CreateEncryptor(byteAESKey, byteAESIV), CryptoStreamMode.Write);
                    sDirection = "AES 암호화";
                    break;
                case (eCryptoAction.Decrypt):
                    csMyCryptoStream = new CryptoStream(fsOutput, RijndaelCipher.CreateDecryptor(byteAESKey, byteAESIV), CryptoStreamMode.Write);
                    sDirection = "AES 암호 해독";
                    break;
            }

            System.Diagnostics.Debug.WriteLine(sDirection + " 시작...");

            try
            {
                //입력 파일에서 읽은 다음 암호화하거나 암호를 해독하고 출력 파일에 씀.
                do
                {
                    iBytesInCurrentBlock = fsInput.Read(byteBuffer, 0, 4096);

                    if (iBytesInCurrentBlock > byteBuffer.Length) throw (new Exception("asdfasdf"));

                    csMyCryptoStream.Write(byteBuffer, 0, iBytesInCurrentBlock);
                    nBytesProcessed += long.Parse(iBytesInCurrentBlock.ToString());
                    System.Diagnostics.Debug.WriteLine(sDirection + " 처리 중 - 처리된 바이트 - " + nBytesProcessed.ToString());
                } while (nBytesProcessed < nFileLength);

                System.Diagnostics.Debug.WriteLine("마침 " + sDirection + ". 처리된 총 바이트 - " + nBytesProcessed.ToString());
            }
            finally
            {
                csMyCryptoStream.Close();
                fsInput.Close();
                fsOutput.Close();
            }
        }

        public static string AES(string InputString, string Key, string IV, eCryptoAction Direction)
        {
            return AES(InputString,
                GetKeyByteArray(Key,32),
                GetKeyByteArray(IV,16),
                Direction);
        }

        public static string AES(string InputString, byte[] byteAESKey, byte[] byteAESIV, eCryptoAction Direction)
        {

            //암호화/암호 해독 프로세스 중 필요한 변수
            //-------------------
            RijndaelManaged RijndaelCipher = new RijndaelManaged();

            PasswordDeriveBytes SecretKey = new PasswordDeriveBytes(byteAESKey, byteAESKey);

            CryptoStream csMyCryptoStream = null;

            MemoryStream ms = null;


            // 암호화나 암호 해독을 위한 설정
            try
            {
                if (Direction == eCryptoAction.Encrypt)
                {
                    ms = new MemoryStream();

                    csMyCryptoStream = new CryptoStream(ms, RijndaelCipher.CreateEncryptor(SecretKey.GetBytes(32), byteAESIV), CryptoStreamMode.Write);

                    byte[] PlainText = System.Text.Encoding.Unicode.GetBytes(InputString);

                    csMyCryptoStream.Write(PlainText, 0, PlainText.Length);

                    csMyCryptoStream.FlushFinalBlock();

                    byte[] CipherBytes = ms.ToArray();

                    return Convert.ToBase64String(CipherBytes);


                }
                else
                {
                    byte[] EncryptedData = Convert.FromBase64String(InputString);
                    ms = new MemoryStream(EncryptedData);

                    csMyCryptoStream = new CryptoStream(ms, RijndaelCipher.CreateDecryptor(SecretKey.GetBytes(32), byteAESIV), CryptoStreamMode.Read);

                    byte[] PlainText = new byte[EncryptedData.Length];

                    int DecryptedCount = csMyCryptoStream.Read(PlainText, 0, PlainText.Length);

                    // 최종 결과 리턴
                    return Encoding.Unicode.GetString(PlainText, 0, DecryptedCount);

                }
            }
            finally
            {

                ms.Close();

                csMyCryptoStream.Close();
            }



        }
        

        public static byte[] GetKeyByteArray(string sPassword, int ByteCount)
        {
            //_ = new byte[ByteCount];

            // 길이가 8자가 아니면 오른쪽을 여백을 채워서 8자를 맞춤.
            sPassword = sPassword.PadRight(ByteCount);

            // sPassword를 ASCII 코드에 해당하는 Integer로 Encoding 한후, byteTemp 대입.
            byte[] byteTemp = Encoding.ASCII.GetBytes(sPassword);

            return byteTemp;
        }

    }
}

