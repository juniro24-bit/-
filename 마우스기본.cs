using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _9장장
{
    public partial class 마우스기본 : Form
    {
        public 마우스기본()
        {
            InitializeComponent();
        }

        private void listBox1_MouseUp(object sender, MouseEventArgs e)
        {
            update("마우스 클릭 감지", e.X, e.Y, e);
        }
        private void update(string msg, int x, int y, MouseEventArgs e)
        {
            string 마우스정보;
            // 리스트박스에 삽입할 문자열 제작
            string m1 = DateTime.Now.ToShortTimeString(); // 현재 시간
            string m2 = string.Format("{0} X:{1}, Y:{2}", msg, x, y); // 이벤트 종류, X, Y
            마우스정보 = m1 + m2; // 문자열 m1, m2 연결
                             //1-클릭 또는 더블클릭 구분
            if (e != null) 마우스정보 = 마우스정보 + string.Format("Clicks:{0}, Delta:{1}," +
            "Buttons:{2}", e.Clicks, e.Delta, e.Button.ToString());
            else 마우스정보 = 마우스정보 + string.Format("Clicks: {0}, ", 2, msg); // 더블 클릭이면
            listBox1.Items.Insert(0, 마우스정보); // 항상 리스트박스의 첫 아이템으로 삽입
            listBox1.TopIndex = 0;
        }

        private void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            update("마우스 클릭 감지", e.X, e.Y, null);
        }
    }
}
