namespace _7장실습_
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() //메인메소드: 프로그램 중 가장 먼저 실행됨
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize(); //모든셋업초기화
            Application.Run(new Form1()); //실행 할 폼
        }
    }
}