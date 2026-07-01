using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DrpDownBox.Properties
{
    public partial class DropDown : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Country.Items.Add(new ListItem("Select Country"," "));
                Country.Items.Add(new ListItem("India", "1"));
                Country.Items.Add(new ListItem("America","2"));
                Country.Items.Add(new ListItem("Australia","3"));
                Country.Items.Add(new ListItem("SouthAfrica", "4"));
                Country.Items.Add(new ListItem("Newzealand", "5"));
            }
        }


        protected void Country_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            State.Items.Clear();

            if (Country.SelectedItem.Text == "India")
            {
                State.Items.Add("Andhra Pradesh");
                State.Items.Add("Telangana");
                State.Items.Add("Karnataka");
            }
            else if (Country.SelectedItem.Text == "USA")
            {
                State.Items.Add("California");
                State.Items.Add("Texas");
                State.Items.Add("Florida");
            }
            else if (Country.SelectedItem.Text == "Australia")
            {
                State.Items.Add("Sydney");
                State.Items.Add("Melbourne");
                State.Items.Add("Brisbane");
            }
            else if (Country.SelectedItem.Text == "SouthAfrica")
            {
                State.Items.Add("Cape Town");
                State.Items.Add("Johannesburg");
                State.Items.Add("Durban");
            }
            else if (Country.SelectedItem.Text == "Newzealand")
            {
                State.Items.Add("Auckland");
                State.Items.Add("Wellington");
                State.Items.Add("Christchurch");
            }
        }


        protected void State_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedCountryndState.Text = "Selected country is " + Country.SelectedItem.Text + " and Selected State is " + State.SelectedItem.Text;
        }
    }

}
