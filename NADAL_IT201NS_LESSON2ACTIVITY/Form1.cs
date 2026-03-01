using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NADAL_IT201NS_LESSON2ACTIVITY
{
    public partial class Form1 : Form
    {
       
        private int _runningTotalUnits;

        public Form1()
        {
            InitializeComponent();

            
            this.button1.Click += Button1_Click;     
            this.button2.Click += Button2_Click;     
            this.button3.Click += Button3_Click;     

            
            PopulatePrograms();
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.dateTimePicker1.Value = DateTime.Now;

            _runningTotalUnits = 0;
        }

        
        private void PopulatePrograms()
        {
            var engineeringPrograms = new[]
            {
                "Civil Engineering",
                "Mechanical Engineering",
                "Electrical Engineering",
                "Computer Engineering",
                "Electronics Engineering",
                "Chemical Engineering",
                "Industrial Engineering",
                "Environmental Engineering"
            };

            this.comboBox1.Items.Clear();
            this.comboBox1.Items.AddRange(engineeringPrograms);
        }

        
        private void Button1_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Select an image";
                ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif;*.tiff|All Files|*.*";
                ofd.Multiselect = false;

                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        
                        if (this.pictureBox1.Image != null)
                        {
                            var old = this.pictureBox1.Image;
                            this.pictureBox1.Image = null;
                            old.Dispose();
                        }

                        
                        using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                        {
                            var img = Image.FromStream(fs);
                         
                            this.pictureBox1.Image = new Bitmap(img);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Failed to load image: " + ex.Message, "Image Load Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        
        private void Button2_Click(object sender, EventArgs e)
        {
            
            try
            {
                
                string courseNumber = this.textBox5.Text.Trim();   
                string courseCode = this.textBox6.Text.Trim();     
                string courseDesc = this.textBox7.Text.Trim();     
                string time = this.textBox10.Text.Trim();          
                string day = this.textBox11.Text.Trim();          

               
                double lectureUnits = 0.0;
                double labUnits = 0.0;
                double.TryParse(this.textBox8.Text.Trim(), out lectureUnits);
                double.TryParse(this.textBox9.Text.Trim(), out labUnits);

                
                double creditUnitsDouble = lectureUnits + labUnits;
                this.textBox12.Text = creditUnitsDouble.ToString("0.##"); 

               
                if (this.dataGridView1 != null)
                {
                    int nextIndex = this.dataGridView1.Rows.Count + 1;
                    this.dataGridView1.Rows.Add(
                        nextIndex.ToString(),                 
                        courseCode,                           
                        courseDesc,                           
                        lectureUnits.ToString("0.##"),        
                        labUnits.ToString("0.##"),            
                        creditUnitsDouble.ToString("0.##"),   
                        time,                                 
                        day                                 
                    );
                }

                
                int creditUnitsRounded = (int)Math.Round(creditUnitsDouble);
                _runningTotalUnits += creditUnitsRounded;

                if (this.textBox14 != null)
                    this.textBox14.Text = _runningTotalUnits.ToString(); 
                if (this.textBox23 != null)
                    this.textBox23.Text = _runningTotalUnits.ToString(); 

                

                double totalTuitionFeeTop = 0.0;
                double labFeeTop = 0.0;
                double miscFeeTop = 0.0;
                double ciscoLabFeeTop = 0.0;
                double examBookletFeeTop = 0.0;

                double.TryParse(this.textBox13.Text.Trim(), out totalTuitionFeeTop);
                double.TryParse(this.textBox15.Text.Trim(), out labFeeTop);
                double.TryParse(this.textBox16.Text.Trim(), out miscFeeTop);
                double.TryParse(this.textBox17.Text.Trim(), out ciscoLabFeeTop);
                double.TryParse(this.textBox19.Text.Trim(), out examBookletFeeTop);

                
                if (this.textBox22 != null)
                    this.textBox22.Text = labFeeTop.ToString("0.##");
                if (this.textBox25 != null)
                    this.textBox25.Text = ciscoLabFeeTop.ToString("0.##");
                if (this.textBox26 != null)
                    this.textBox26.Text = examBookletFeeTop.ToString("0.##");

                
                double bottom22 = 0.0, bottom25 = 0.0, bottom26 = 0.0;
                double.TryParse(this.textBox22.Text.Trim(), out bottom22);
                double.TryParse(this.textBox25.Text.Trim(), out bottom25);
                double.TryParse(this.textBox26.Text.Trim(), out bottom26);

                double sumBottomFees = bottom22 + bottom25 + bottom26;

                
                if (this.textBox27 != null)
                    this.textBox27.Text = sumBottomFees.ToString("0.##");

                
                this.textBox21.Text = sumBottomFees.ToString("0.##"); 

                double aggregatedTop = totalTuitionFeeTop + labFeeTop + miscFeeTop + ciscoLabFeeTop + examBookletFeeTop;
                this.textBox18.Text = aggregatedTop.ToString("0.##"); 

                
                if (this.textBox20 != null)
                    this.textBox20.Text = totalTuitionFeeTop.ToString("0.##"); 

                if (this.textBox24 != null)
                    this.textBox24.Text = aggregatedTop.ToString("0.##"); 

              
                this.textBox5.Text = string.Empty;
                this.textBox6.Text = string.Empty;
                this.textBox7.Text = string.Empty;
                this.textBox8.Text = string.Empty;
                this.textBox9.Text = string.Empty;
                this.textBox10.Text = string.Empty;
                this.textBox11.Text = string.Empty;
                this.textBox12.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Failed to submit course data: " + ex.Message, "Submit Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void Button3_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(this, "Clear all entered data?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            ClearAllInputs();
            _runningTotalUnits = 0;
            if (this.textBox14 != null) this.textBox14.Text = string.Empty;
            if (this.textBox23 != null) this.textBox23.Text = string.Empty;
        }

        
        private void ClearAllInputs()
        {
           
            ClearControls(this.Controls);

            
            try
            {
                if (this.dataGridView1 != null && !this.dataGridView1.IsDisposed)
                {
                    this.dataGridView1.Rows.Clear();
                }
            }
            catch
            {
                
            }

           
            if (this.dateTimePicker1 != null && !this.dateTimePicker1.IsDisposed)
            {
                this.dateTimePicker1.Value = DateTime.Now;
            }

            
            PopulatePrograms();
        }

        private void ClearControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is TextBox tb)
                {
                    tb.Text = string.Empty;
                }
                else if (c is ComboBox cb)
                {
                    cb.SelectedIndex = -1;
                    cb.Text = string.Empty;
                }
                else if (c is DateTimePicker dtp)
                {
                    dtp.Value = DateTime.Now;
                }
                else if (c is PictureBox pb)
                {
                    if (pb.Image != null)
                    {
                        try
                        {
                            var old = pb.Image;
                            pb.Image = null;
                            old.Dispose();
                        }
                        catch { }
                    }
                }
                else if (c.HasChildren)
                {
                    ClearControls(c.Controls);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {
                
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
