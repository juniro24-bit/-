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
    public partial class 키보드기본 : Form
    {
        public 키보드기본()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {//버튼2에게 포커스 주고 진한컬러 주고, 자기는 연한 컬러로
            button2.Focus();
            button2.BackColor = Color.DarkGray;
            button1.BackColor = Color.LightGray;
        }

        private void button2_Click(object sender, EventArgs e)
        {//버튼1에게 포커스 주고 진한컬러 주고, 자기는 연한 컬러로
            button1.Focus();
            button1.BackColor = Color.DarkGray;
            button2.BackColor = Color.LightGray;

        }
    }
}
