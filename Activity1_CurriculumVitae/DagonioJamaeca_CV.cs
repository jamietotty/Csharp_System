using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Activity1_CurriculumVitae
{
    public partial class DagonioJamaeca_CV : Form
    {
        public DagonioJamaeca_CV(string JobDescription)
        {
            InitializeComponent();
            jobdescription.Text = JobDescription;


        }

        private void jobdescription_Click(object sender, EventArgs e)
        {

        }
    }
}
