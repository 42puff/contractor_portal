using ContractorDesktopApp.Models;
using ContractorDesktopApp.Services;

namespace ContractorDesktopApp
{
    public partial class Form1 : Form
    {
        private readonly ApiClient _apiClient = new ApiClient();

        public Form1()
        {
            InitializeComponent();

            txtInn.KeyPress += OnlyDigits_KeyPress;
            txtKpp.KeyPress += OnlyDigits_KeyPress;
            txtGln.KeyPress += OnlyDigits_KeyPress;
            txtPostalCode.KeyPress += OnlyDigits_KeyPress;
            txtBik.KeyPress += OnlyDigits_KeyPress;
            txtCheckingAccount.KeyPress += OnlyDigits_KeyPress;
            txtCorrAccount.KeyPress += OnlyDigits_KeyPress;

            txtInn.MaxLength = 12;
            txtKpp.MaxLength = 9;
            txtGln.MaxLength = 13;
            txtPostalCode.MaxLength = 6;
            txtBik.MaxLength = 9;
            txtCheckingAccount.MaxLength = 20;
            txtCorrAccount.MaxLength = 20;

            Text = "Портал создания контрагентов";
            txtCountry.Text = "Россия";
            clbSystems.CheckOnClick = true;
        }
        private void OnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadSystemsAsync();
        }

        private async Task LoadSystemsAsync()
        {
            try
            {
                clbSystems.Items.Clear();

                List<Server> servers = await _apiClient.GetServersAsync();

                foreach (Server server in servers)
                {
                    clbSystems.Items.Add(server, true);
                }

                if (servers.Count == 0)
                {
                    rtbResult.Text = "Системы выгрузки не найдены.";
                }
            }
            catch (Exception ex)
            {
                rtbResult.Text = "Ошибка загрузки систем: " + ex.Message;
            }
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                btnSubmit.Enabled = false;
                btnSubmit.Text = "Отправка...";
                rtbResult.Clear();

                ContractorRequest request = BuildContractorRequest();

                ApiResponse response = await _apiClient.CreateContractorAsync(request);

                ShowSuccessResult(response);
                ClearForm();
            }
            catch (Exception ex)
            {
                rtbResult.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                btnSubmit.Enabled = true;
                btnSubmit.Text = "Создать контрагента и выгрузить";
            }
        }


        private ContractorRequest BuildContractorRequest()
        {
            return new ContractorRequest
            {
                name = txtName.Text.Trim(),
                inn = txtInn.Text.Trim(),
                kpp = txtKpp.Text.Trim(),
                gln = txtGln.Text.Trim(),

                address = new Address
                {
                    country = txtCountry.Text.Trim(),
                    region = txtRegion.Text.Trim(),
                    postal_code = txtPostalCode.Text.Trim(),
                    city = txtCity.Text.Trim(),
                    street = txtStreet.Text.Trim(),
                    house = txtHouse.Text.Trim(),
                    building = txtBuilding.Text.Trim()
                },

                bank_details = new BankDetails
                {
                    bik = txtBik.Text.Trim(),
                    checking_account = txtCheckingAccount.Text.Trim(),
                    corr_account = txtCorrAccount.Text.Trim()
                },

                responsible_email = txtEmail.Text.Trim(),
                owner = txtOwner.Text.Trim(),
                systems = GetSelectedSystemIds()
            };
        }

        private List<int> GetSelectedSystemIds()
        {
            List<int> selectedIds = new List<int>();

            foreach (object item in clbSystems.CheckedItems)
            {
                if (item is Server server)
                {
                    selectedIds.Add(server.id);
                }
            }

            return selectedIds;
        }

        private void ShowSuccessResult(ApiResponse response)
        {
            rtbResult.Text = $"Контрагент успешно создан\n";
            rtbResult.AppendText($"ID: {response.contractor_id}\n\n");

            if (response.generated_files != null && response.generated_files.Count > 0)
            {
                rtbResult.AppendText("Созданные XML-файлы:\n");

                foreach (GeneratedFile file in response.generated_files)
                {
                    rtbResult.AppendText($"- {file.server}: {file.filename}\n");
                }

                rtbResult.AppendText("\n");
            }

            if (response.uploads != null && response.uploads.Count > 0)
            {
                rtbResult.AppendText("Статус выгрузки:\n");

                foreach (UploadResult upload in response.uploads)
                {
                    rtbResult.AppendText(
                        $"- {upload.server}: {upload.status} | {upload.filename}\n"
                    );
                }
            }
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtInn.Clear();
            txtKpp.Clear();
            txtGln.Clear();

            txtRegion.Clear();
            txtPostalCode.Clear();
            txtCity.Clear();
            txtStreet.Clear();
            txtHouse.Clear();
            txtBuilding.Clear();

            txtBik.Clear();
            txtCheckingAccount.Clear();
            txtCorrAccount.Clear();

            txtOwner.Clear();
            txtEmail.Clear();

            txtCountry.Text = "Россия";
        }
    }
}