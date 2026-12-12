using System.IO;
using System.Net.Sockets;
using BloodBank.Networking;

namespace hospital_client
{
    public partial class requestBloodPage : UserControl
    {
        private HospitalTcpClient? tcpClient;
        private readonly CancellationTokenSource submitCancellation = new();

        public requestBloodPage()
        {
            InitializeComponent();
            btnSubmit.Click += btnSubmit_Click;
            Disposed += (_, _) => submitCancellation.Cancel();
        }

        internal void AttachTcpClient(HospitalTcpClient client)
        {
            tcpClient = client;
        }

        public event EventHandler? RequestSaved;

        private async void btnSubmit_Click(object? sender, EventArgs e)
        {
            string patientName = txtPatientName.Text.Trim();
            string hospitalName = txtHospitalName.Text.Trim();
            string? bloodType = cmbBloodType.SelectedItem?.ToString();
            string? priority = cmbPriority.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(patientName) || string.IsNullOrWhiteSpace(hospitalName) ||
                bloodType == null || priority == null || nudUnits.Value <= 0)
            {
                MessageBox.Show(this, "Enter the patient and hospital names, select a blood type and priority, and request at least one unit.",
                    "Request Details Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tcpClient?.IsConnected != true)
            {
                MessageBox.Show(this, "Connect to the Blood Bank server from the Dashboard before submitting a request.",
                    "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSubmit.Enabled = false;
            try
            {
                NetworkMessage request = new()
                {
                    Type = "SubmitBloodRequest",
                    RequestId = Guid.NewGuid().ToString("N"),
                    PatientName = patientName,
                    Hospital = hospitalName,
                    BloodType = bloodType,
                    UnitsRequired = decimal.ToInt32(nudUnits.Value),
                    Priority = priority
                };

                NetworkMessage response = await tcpClient.SubmitBloodRequestAsync(
                    request, submitCancellation.Token);
                if (response.Type == "BloodRequestResponse" && response.GeneratedRequestId.HasValue)
                {
                    RequestSaved?.Invoke(this, EventArgs.Empty);
                }

                bool accepted = response.Type == "BloodRequestResponse" && response.Success == true;
                string result = response.Message ?? "The server returned no details.";
                if (response.GeneratedRequestId.HasValue)
                {
                    result += Environment.NewLine + $"Request ID: {response.GeneratedRequestId.Value}.";
                }

                MessageBox.Show(this, result, accepted ? "Request Result" : "Request Error",
                    MessageBoxButtons.OK,
                    accepted && response.Status == "Approved"
                        ? MessageBoxIcon.Information
                        : accepted ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
            }
            catch (OperationCanceledException) when (submitCancellation.IsCancellationRequested)
            {
            }
            catch (Exception ex) when (ex is IOException or SocketException or InvalidOperationException or ObjectDisposedException or InvalidDataException or System.Text.Json.JsonException)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show(this, "The request could not be confirmed by the server. Do not resubmit until you verify its status.\n\n" + ex.Message,
                        "Request Not Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && !submitCancellation.IsCancellationRequested)
                {
                    btnSubmit.Enabled = true;
                }
            }
        }

        private void requestBloodPage_Load(object sender, EventArgs e)
        {

        }
    }
}
