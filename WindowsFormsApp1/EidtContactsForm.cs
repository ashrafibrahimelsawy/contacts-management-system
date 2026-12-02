using BuisniesLayer;
using Contacts_Solution__class_library_;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class EidtContactsForm : Form
    {
        enum enmode { addnew=1,update=2};

        private int contactid;
        private ClsContact contact;
        private enmode mode;
        public EidtContactsForm(int id)
        {
            InitializeComponent();
            contactid = id;
            if (id == -1)
            {
                this.mode = enmode.addnew;
            }
            else
            {
                this.mode = enmode.update;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void FillCountriesInComboBox()
        {
            DataTable dt = ClsCountries.ListCountries();
            foreach (DataRow dr in dt.Rows)
            {
                CbCountry.Items.Add(dr["countryname"]);
            }

        }
        private void LoadData()
        {
            if (this.mode == enmode.addnew)
            {

                Editlabel.Text = "Add New Contact";
                Idlabel.Text = "";
                idlabel2.Text = "???";
            }
            else
            {
                Editlabel.Text = "Edit Contact ID:";
                Idlabel.Text = contactid.ToString();
                idlabel2.Text = contactid.ToString();
                contact =  ClsContact.FindContactById(this.contactid);

                if (contact == null)
                {
                    MessageBox.Show("Contact Does Not Exist");
                    this.Close();
                }
                else
                {
                    Firstnamebox.Text = contact.FirstName;
                    LastNameBox.Text = contact.Lastname;
                    Emailbox.Text = contact.Email;
                    Phonebox.Text = contact.Phone;
                    Addressbox.Text = contact.Address;
                    Dataofbirthpicker.Value = contact.DateOfBirth;
                    CbCountry.Text = ClsCountries.FindCountryByID(contact.countryid).countryName;
                    CbCountry.SelectedIndex = CbCountry.FindString(ClsCountries.FindCountryByID(contact.countryid).countryName);
                }
            }
        }
        private void EidtContactsForm_Load(object sender, EventArgs e)
        {
            LoadData(); 
            FillCountriesInComboBox();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (contact == null)
            {
                contact = new ClsContact();
            }
            ClsCountries country = ClsCountries.FindCountryByName(CbCountry.Text);
            if (country == null)
            {
                MessageBox.Show("Please select a country.");
                return;
            }
            int countryid = country.countryId;
            contact.FirstName = Firstnamebox.Text;
            contact.Lastname = LastNameBox.Text;
            contact.Email = Emailbox.Text;
            contact.Phone = Phonebox.Text;
            contact.Address = Addressbox.Text;
            contact.DateOfBirth = Dataofbirthpicker.Value;
            contact.countryid = countryid;
           if (contact.Save())
            {
                MessageBox.Show("Contact Saved Succesfully");
            }
           else
            {
                MessageBox.Show("couldnt Save contact");
                return;
            }

           contactid = contact.id;
           this.mode =enmode.update;
            Editlabel.Text = "Edit Contact ID:";
            Idlabel.Text = contactid.ToString();
            idlabel2.Text = contactid.ToString();
            



        }
    }
}
