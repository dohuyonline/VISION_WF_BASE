using System;
using System.Net;
using ProjectCommon.Points;

namespace ProjectCommon.Parameters
{
    public class cValueTypeConvert
    {
        public static bool Set(Type pT, string pSouce,out dynamic pDest)
        {
            try
            {
                if(pT == null)
                {

                }
                bool ok = false;

                     if (pT == typeof(byte    )) { ok = byte    .TryParse(pSouce, out byte     temp); pDest = temp;   }
                else if (pT == typeof(ushort  )) { ok = ushort  .TryParse(pSouce, out ushort   temp); pDest = temp;   }
                else if (pT == typeof(uint    )) { ok = uint    .TryParse(pSouce, out uint     temp); pDest = temp;   }
                else if (pT == typeof(ulong   )) { ok = ulong   .TryParse(pSouce, out ulong    temp); pDest = temp;   }
                else if (pT == typeof(short   )) { ok = short   .TryParse(pSouce, out short    temp); pDest = temp;   }
                else if (pT == typeof(int     )) { ok = int     .TryParse(pSouce, out int      temp); pDest = temp;   }
                else if (pT == typeof(long    )) { ok = long    .TryParse(pSouce, out long     temp); pDest = temp;   }
                else if (pT == typeof(float   )) { ok = float   .TryParse(pSouce, out float    temp); pDest = temp;   }
                else if (pT == typeof(double  )) { ok = double  .TryParse(pSouce, out double   temp); pDest = temp;   }
                else if (pT == typeof(bool    )) { ok = bool    .TryParse(pSouce, out bool     temp); pDest = temp;   }
                else if (pT == typeof(string  )) { ok = true;                                         pDest = pSouce == null? "": pSouce.ToString();   }
                else if (pT == typeof(sPoint2D)) { ok = sPoint2D.TryParse(pSouce, out sPoint2D temp); pDest = temp;   }
                else if (pT == typeof(sPoint3D)) { ok = sPoint3D.TryParse(pSouce, out sPoint3D temp); pDest = temp;   }
                else if (pT == typeof(sPoint4D)) { ok = sPoint4D.TryParse(pSouce, out sPoint4D temp); pDest = temp;   }
                else if (pT == typeof(sPoint5D)) { ok = sPoint5D.TryParse(pSouce, out sPoint5D temp); pDest = temp;   }
                else if (pT == typeof(sPoint6D)) { ok = sPoint6D.TryParse(pSouce, out sPoint6D temp); pDest = temp;   }
                else if (pT == typeof(sPoint7D)) { ok = sPoint7D.TryParse(pSouce, out sPoint7D temp); pDest = temp;   }
                else if (pT == typeof(sPoint8D)) { ok = sPoint8D.TryParse(pSouce, out sPoint8D temp); pDest = temp;   }
                else if (pT == typeof(sPoint8D)) { ok = sPoint8D.TryParse(pSouce, out sPoint8D temp); pDest = temp;   }
                else if (pT == typeof(IPAddress)) { ok = IPAddress.TryParse(pSouce, out IPAddress temp); pDest = temp;   }
                else if (pT?.IsEnum == true)
                {
                    pDest = null;
                    foreach(Enum e in pT.GetEnumValues())
                    {
                        if(pDest == null) pDest = e;
                        if(e.ToString() == pSouce) 
                        {
                            ok = true;
                            pDest = e;
                            break;
                        }
                        else
                        {
                           
                        }
                    }
                }
                else
                {

                    throw new Exception("지정 되지 않은 형식");
                }
                return ok;
            }
            catch
            {
                throw;
            }
        }

    }
}
