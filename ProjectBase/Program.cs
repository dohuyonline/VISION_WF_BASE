using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows.Forms;

namespace VisionBase
{
    [SuppressMessage("Style", "IDE1006:명명 스타일")]
    internal static class Program
    {
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // 중복 실행 안내를 포함해 시작 단계의 메시지도 공통 팝업 테마를 사용합니다.
            cStyle.Initialize(eStyleTheme.NavyBlue);

           string strProg = System.Environment.GetCommandLineArgs()[0];
            strProg = Path.GetFileName(strProg);
            strProg = strProg.Replace(".vshost", "");

            new System.Threading.Mutex(true, strProg, out bool bCreatedNew);

            if (bCreatedNew)// 이중 실행 방지.
            {
                //Application.EnableVisualStyles();
                //Application.SetCompatibleTextRenderingDefault(false);
                //Application.Run(new Form1());

                //cDpi.SetProcessDpiAwareness(0);
                Application.Run(new cFrmInitializer());
            }
            else
            {
                cPopupMsgBox.Show(strProg + " is already running!", strProg, MessageBoxButtons.OK);
                return;
            }
        }

    }
}
 
