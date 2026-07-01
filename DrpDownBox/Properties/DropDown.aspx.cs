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
                Country.Items.Add(new ListItem("USA","2"));
                Country.Items.Add(new ListItem("Australia","3"));
                Country.Items.Add(new ListItem("SouthAfrica", "4"));
                Country.Items.Add(new ListItem("Newzealand", "5"));
            }
            State.Items.Add("Select State");
            Cities.Items.Add("Select City");
        }


        protected void Country_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            State.Items.Clear();
            Cities.Items.Clear();

            State.Items.Add("Select State");
            Cities.Items.Add("Select City");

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
            Cities.Items.Clear();
            if(State.SelectedItem.Text == "Andhra Pradesh")
            {
                Cities.Items.Add("Visakhapatnam");
                Cities.Items.Add("Vijayawada");
                Cities.Items.Add("Guntur");
            }
            else if (State.SelectedItem.Text == "Telangana")
            {
                Cities.Items.Add("Hyderabad");
                Cities.Items.Add("Warangal");
                Cities.Items.Add("Nizamabad");
            }
            else if (State.SelectedItem.Text == "Karnataka")
            {
                Cities.Items.Add("Bangalore");
                Cities.Items.Add("Mysore");
                Cities.Items.Add("Mangalore");
            }
            else if(State.SelectedItem.Text == "California")
            {
                Cities.Items.Add("Los Angeles");
                Cities.Items.Add("San Francisco");
                Cities.Items.Add("San Diego");
            }
            else if (State.SelectedItem.Text == "Texas")
            {
                Cities.Items.Add("Houston");
                Cities.Items.Add("Dallas");
                Cities.Items.Add("Austin");
            }
            else if (State.SelectedItem.Text == "Florida")
            {
                Cities.Items.Add("Miami");
                Cities.Items.Add("Orlando");
                Cities.Items.Add("Tampa");
            }
            else if (State.SelectedItem.Text == "Sydney")
            {
                Cities.Items.Add("Bondi Beach");
            }
            else if(State.SelectedItem.Text == "Melbourne")
            {
                Cities.Items.Add("St Kilda");
            }
            else if (State.SelectedItem.Text == "Brisbane")
            {
                Cities.Items.Add("South Bank");
            }
            else if (State.SelectedItem.Text == "Cape Town")
            {
                Cities.Items.Add("Table Mountain");
            }
            else if (State.SelectedItem.Text == "Johannesburg")
            {
                Cities.Items.Add("Soweto");
            }
            else if (State.SelectedItem.Text == "Durban")
            {
                Cities.Items.Add("uShaka Marine World");
            }
            else if (State.SelectedItem.Text == "Auckland")
            {
                Cities.Items.Add("Sky Tower");
            }
            else if (State.SelectedItem.Text == "Wellington")
            {
                Cities.Items.Add("Te Papa Museum");
            }
            else if (State.SelectedItem.Text == "Christchurch")
            {
                Cities.Items.Add("Christchurch Botanic Gardens");
            }
            
        }

        protected void Cities_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedCountryndStateCity.Text = "Selected Country: " + Country.SelectedItem.Text + ", Selected State: " + State.SelectedItem.Text + ", Selected City: " + Cities.SelectedItem.Text;
        }
    }

}
