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
    public partial class _11장 : Form
    {
        public _11장()
        {
            InitializeComponent();
            treeView1.ExpandAll();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {//리스트뷰의 VIEW속성을 큰아이콘보기로 변경해라
            listView1.View = View.LargeIcon;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.SmallIcon;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.List;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Tile;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Details;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {//리스트뷰의 보기 값을 변경
            if (comboBox1.SelectedIndex == 0) listView1.View = View.LargeIcon;

            if (comboBox1.SelectedIndex == 1) listView1.View = View.SmallIcon;

            if (comboBox1.SelectedIndex == 2) listView1.View = View.List;

            if (comboBox1.SelectedIndex == 3) listView1.View = View.Tile;

            if (comboBox1.SelectedIndex == 4) listView1.View = View.Details;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {//리스트뷰에서 하나 이상의 아이템을 클릭하면
            string str = "";
            foreach (ListViewItem obj in listView1.SelectedItems)
            {
                ListViewItem.ListViewSubItemCollection sub = obj.SubItems;
                str = str + sub[0].Text + ", " + sub[1].Text + ", " + sub[2].Text + ", " + sub[3].Text
                                        + ", " + sub[4].Text + "\r\n";
            }
            label1.Text = str;
        }

        private void button1_Click(object sender, EventArgs e)
        {//트리뷰에서 삽입될 노드 이름이 입력되고, 노드가 선택이 되면, 노드를 삽입
            if(textBox1.Text != "" && treeView1.SelectedNode !=null)
            {
                treeView1.SelectedNode.Nodes.Add(new TreeNode(textBox1.Text, 23, 36));
                textBox1.Text = ""; textBox1.Focus(); //텍스트박스 비우기 & 포커스 주기
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {//삭제할 노드를 선택했다면, 해당노드와 자식노드까지 삭제
            if (treeView1.SelectedNode != null)
                treeView1.Nodes.Remove(treeView1.SelectedNode);// 한번 삭제하면 선택을 안해도 삭제 안하는 문제 있음(27p참고)
            treeView1.SelectedNode = null;

        }
      
    }
}
