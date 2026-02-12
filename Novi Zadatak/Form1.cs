using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Novi_Zadatak
{
    public partial class Form1 : Form
    {
        public List<Klasa> Stvari = new List<Klasa>();
        public List<Klasa> aa = new List<Klasa>();
        public List<Klasa> bb = new List<Klasa>();
        public List<Klasa> cc = new List<Klasa>();
        public List<Klasa> dd = new List<Klasa>();
        public Form1()
        {
            InitializeComponent();
            Lista.DataSource = null;
            using (StreamReader reader = new StreamReader("Stvari.txt"))
            {
                string sadrzaj = reader.ReadToEnd();

                Stvari = sadrzaj
                .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(red =>
                {
                    var dijelovi = red.Split(new[] { '-', '–' }, StringSplitOptions.RemoveEmptyEntries);

                    return new Klasa
                    {
                        atr1 = int.Parse(dijelovi[0]),
                        atr2 = int.Parse(dijelovi[1]),
                        atr3 = int.Parse(dijelovi[2]),
                        atr4 = int.Parse(dijelovi[3]),
                    };
                })
            .ToList();

            }
            Lista.DataSource = Stvari;
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            resetFilterahaha();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        void resetFilterahaha()
        {
            bool a=checkBox1.Checked;
            bool b=checkBox2.Checked;
            bool c=checkBox3.Checked;
            bool d=checkBox4.Checked;

            if (a)
            {
                aa.Clear();
                foreach (Klasa s in Stvari)
                    if (s.atr1 > 5)
                        aa.Add(s);

                Lista.DataSource = null;
                Lista.DataSource = aa;
                if (b)
                {
                    bb.Clear();
                    foreach (Klasa s in aa)
                        if (s.atr2 > 6)
                            bb.Add(s);

                    Lista.DataSource = null;
                    Lista.DataSource = bb;

                    if (c)
                    {
                        cc.Clear();
                        foreach (Klasa s in bb)
                            if (s.atr3 > 7)
                                cc.Add(s);
                        Lista.DataSource = null;
                        Lista.DataSource = cc;

                        if (d)
                        {
                            dd.Clear();
                            foreach (Klasa s in cc)
                                if (s.atr4 > 8)
                                    dd.Add(s);
                            Lista.DataSource = null;
                            Lista.DataSource = dd;
                        }


                    }




                }

            }
            else if(b)
                {
                bb.Clear();
                foreach (Klasa s in Stvari)
                    if (s.atr2 > 6)
                        bb.Add(s);
                Lista.DataSource = null;
                Lista.DataSource = bb;
                if (c)
                {
                    cc.Clear();
                    foreach (Klasa s in bb)
                        if (s.atr3 > 7)
                            cc.Add(s);
                    Lista.DataSource = null;
                    Lista.DataSource = cc;
                    if (d)
                    {
                        dd.Clear();
                        foreach (Klasa s in cc)
                            if (s.atr4 > 8)
                                dd.Add(s);
                        Lista.DataSource = null;
                        Lista.DataSource = dd;
                    }
                }
            }else if (c) {
                cc.Clear();
                foreach (Klasa s in Stvari)
                    if (s.atr3 > 7)
                        cc.Add(s);
                Lista.DataSource = null;
                Lista.DataSource = cc;
                if (d)
                {
                    dd.Clear();
                    foreach (Klasa s in cc)
                        if (s.atr4 > 8)
                            dd.Add(s);
                    Lista.DataSource = null;
                    Lista.DataSource = dd;
                }
            } else if (d)
            {
                dd.Clear();
                foreach (Klasa s in Stvari)
                    if (s.atr4 > 8)
                        dd.Add(s);
                Lista.DataSource = null;
                Lista.DataSource = dd;
            }
            else




            {
                Lista.DataSource = null;
                Lista.DataSource = Stvari;
                
            }
            
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

            resetFilterahaha();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            resetFilterahaha();

        }


        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

            resetFilterahaha();
        }
    
    }

}
