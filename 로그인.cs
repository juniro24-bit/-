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
    public partial class 로그인 : Form
    {
        public 로그인()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {//아이디 비번 체크해서 맞으면 메인 폼을 보이기

            if (textBox1.Text == "abc")
                if (textBox2.Text == "123")
                {
                    MessageBox.Show("abc님의 로그인을 환영합니다.");
                    _9장장.Form1 f9 = new _9장장.Form1();
                    this.Hide(); //로그인 폼이 숨겨짐
                    f9.ShowDialog();
                    this.Close(); //로그인 폼이 종료
                  
                }
                else
                {
                    MessageBox.Show("비밀번호 오류 : 재입력하세요.");//비밀번호 틀림
                    textBox2.Text = "";
                    textBox2.Focus();//커서위치
                }
            else
            {
                MessageBox.Show("아이디 오류 : 재입력하세요.");//아이디 오류
                textBox1.Text = textBox2.Text = "";
                textBox1.Focus();//커서위치
            }








        }
    }
}
