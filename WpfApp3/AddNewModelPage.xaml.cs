using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for AddNewModelPage.xaml
    /// </summary>
    public partial class AddNewModelPage : Window
    {
        public static MainWindow mainPage;
        JsonModel model;
        UserUC _selectedUC;
        string _path;
        bool bAddActive = false;
        bool bUpdateActive = false;
        public AddNewModelPage(JsonModel jsonModel, string path, UserUC selectedUc)
        {
            InitializeComponent();

            this.model = jsonModel;
            _path = path;
            _selectedUC = selectedUc;

            Init();

            if (selectedUc == null) 
            {
                bAddActive = true;
                bUpdateActive = false;
            }
            else if (selectedUc != null && selectedUc.txtId.Text == "")
            {
                var maxId = model.Models.Select(x => x.Id)
                        .DefaultIfEmpty(0) // Liste boşsa 0 döner
                        .Max();
                txtId.Text = (maxId + 1).ToString();

                bAddActive = true;
                bUpdateActive = false;
            }
            else
            {
                bAddActive = false;
                bUpdateActive = true;
            }
        }

        private void Init()
        {
            if (bAddActive)
            {
                var maxId = model.Models.Select(x => x.Id).ToList().Max();
                txtId.Text = (maxId + 1).ToString();
            }
            else
            {
                txtId.Text = _selectedUC.txtId.Text;
                txtName.Text = _selectedUC.txtName.Text;
                txtCity.Text = _selectedUC.txtCity.Text;
                txtCountry.Text = _selectedUC.txtCountry.Text;
                txtDescription.Text = _selectedUC.txtDescription.Text;
            }
        }

        private void btnOnayla_Click(object sender, RoutedEventArgs e)
        {
            if (bAddActive)
            {
                Model _model = new Model();
                _model.Id = Convert.ToInt32(txtId.Text.ToString());
                _model.Name = txtName.Text.ToString();
                _model.City = txtCity.Text.ToString();
                _model.Country = txtCountry.Text.ToString();
                _model.Description = txtDescription.Text.ToString();

                model.Models.Add(_model);

                model.WriteFileJson(_path, model);
                mainPage.AddToTheList();
                Init();
            }
            else // update işlemi
            {
                Model _model = new Model();
                _model.Id = Convert.ToInt32(txtId.Text.ToString());
                _model.Name = txtName.Text.ToString();
                _model.City = txtCity.Text.ToString();
                _model.Country = txtCountry.Text.ToString();
                _model.Description = txtDescription.Text.ToString();

                var findModel = model.Models.Where(x=>x.Id == _model.Id).Select(x=>x).FirstOrDefault();

                if (findModel != null)
                {
                    findModel.Id = _model.Id;
                    findModel.Name = _model.Name;
                    findModel.City = _model.City;
                    findModel.Country = _model.Country;
                    findModel.Description = _model.Description;
                }

                model.WriteFileJson(_path, model);
                mainPage.AddToTheList();
                Init();
            }                
        }

        private void btnVazgec_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
