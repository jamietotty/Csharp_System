using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Activity1_CurriculumVitae
{
    public partial class CV_Input_Form : Form
    {
        public CV_Input_Form()
        {
            InitializeComponent();
        }

        private void CV_Input_Form_Load(object sender, EventArgs e)
        {
            this.Text = "Input Form";

            /*---------------CERTIFICATIONS-------------*/
            listViewCertifications.View = View.Details;
            listViewCertifications.FullRowSelect = true;
            listViewCertifications.GridLines = true;

            listViewCertifications.Columns.Add("Certificate Name", 150);
            listViewCertifications.Columns.Add("Description", 200);
            listViewCertifications.Columns.Add("Issuing Organization", 150);
            listViewCertifications.Columns.Add("Date Issued", 100);


            /*---------------WORK EXPERIENCE-------------*/
            listViewWorkExperience.View = View.Details;
            listViewWorkExperience.FullRowSelect = true;
            listViewWorkExperience.GridLines = true;

            listViewWorkExperience.Columns.Add("Company Name", 100);
            listViewWorkExperience.Columns.Add("Job Title", 100);
            listViewWorkExperience.Columns.Add("Job Description", 300);
        }

        private List<Certification> certifications = new List<Certification>();
        public class Certification
        {
            public string CertificateName { get; set; }
            public string Description { get; set; }
            public string IssuingOrganization { get; set; }
            public DateTime DateIssued { get; set; }
        }

        private List<WorkExperience> workExperiences = new List<WorkExperience>();

        public class WorkExperience
        {
            public string CompanyName { get; set; }
            public string JobTitle { get; set; }
            public string JobDescription { get; set; }
         }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void title_Click(object sender, EventArgs e)
        {

        }

        private void college_lbl_Click(object sender, EventArgs e)
        {

        }

        private void line1_lbl_Click(object sender, EventArgs e)
        {

        }

        private void contactinfo_tb_TextChanged(object sender, EventArgs e)
        {

        }

        private void refn_tb_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddCertification_Click(object sender, EventArgs e)
        {
            Certification cert = new Certification()
            {
                CertificateName = txtCertificateName.Text,
                Description = txtDescription.Text,
                IssuingOrganization = txtIssuingOrg.Text,
                DateIssued = dtpDateIssue.Value
            };

            certifications.Add(cert);

            
            listViewCertifications.Items.Add(new ListViewItem(new[]
            {
        cert.CertificateName,
        cert.Description,
        cert.IssuingOrganization,
        cert.DateIssued.ToShortDateString()
    }));

            
            txtCertificateName.Clear();
            txtDescription.Clear();
            txtIssuingOrg.Clear();
            dtpDateIssue.Value = DateTime.Now;
        }

        private void txtCertificateName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtIssuingOrg_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtCompanyName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtJobTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtJobDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void listViewWorkExperience_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddWorkEx_Click(object sender, EventArgs e)
        {
            WorkExperience workEx = new WorkExperience()
            {
                CompanyName = txtCompanyName.Text,
                JobTitle = txtJobTitle.Text,
                JobDescription = txtJobDescription.Text
            };

            workExperiences.Add(workEx);


            listViewWorkExperience.Items.Add(new ListViewItem(new[]
            {
        workEx.CompanyName,
        workEx.JobTitle,
        workEx.JobDescription
    }));


            txtCompanyName.Clear();
            txtJobTitle.Clear();
            txtJobDescription.Clear();
        }

        private void generate_btn_Click(object sender, EventArgs e)
        {
            string JobDescription = txtJobDescription.Text;
            DagonioJamaeca_CV preview = new DagonioJamaeca_CV(JobDescription);
            preview.Show();

            this.Hide(); 
            preview.ShowDialog(); 
            this.Show(); 

        }
    }
}
