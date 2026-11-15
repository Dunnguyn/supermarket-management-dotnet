using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Shopmanagement
{
    internal static class BackendApiClient
    {
        private static readonly HttpClient Client;
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
        public static string AccessToken { get; private set; }
        public static string UserName { get; private set; }
        public static string Role { get; private set; }

        static BackendApiClient()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var baseUrl = ConfigurationManager.AppSettings["BackendBaseUrl"] ?? "http://localhost:63187/api/";
            Client = new HttpClient { BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"), Timeout = TimeSpan.FromSeconds(20) };
        }

        public static async Task LoginAsync(string username, string password)
        {
            using (var response = await SendAsync(HttpMethod.Post, "auth/login", new LoginRequestModel { username = username, password = password }, false))
            {
                var result = Json.Deserialize<LoginResponseModel>(await response.Content.ReadAsStringAsync());
                AccessToken = result == null ? null : result.accessToken;
                UserName = result == null || result.user == null ? username : result.user.username;
                Role = result == null || result.user == null ? String.Empty : result.user.role;
            }
        }

        public static async Task<T> GetAsync<T>(string path)
        {
            using (var response = await SendAsync(HttpMethod.Get, path, null, true))
                return Json.Deserialize<T>(await response.Content.ReadAsStringAsync());
        }

        public static async Task<List<T>> GetListAsync<T>(string path)
        {
            var rows = await GetAsync<List<T>>(path);
            return rows ?? new List<T>();
        }

        public static async Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest body)
        {
            using (var response = await SendAsync(HttpMethod.Post, path, body, true))
            {
                var text = await response.Content.ReadAsStringAsync();
                return String.IsNullOrWhiteSpace(text) ? default(TResponse) : Json.Deserialize<TResponse>(text);
            }
        }

        public static async Task PutAsync<TRequest>(string path, TRequest body)
        {
            using (await SendAsync(HttpMethod.Put, path, body, true)) { }
        }

        public static async Task PutAsync(string path)
        {
            using (await SendAsync(HttpMethod.Put, path, null, true)) { }
        }

        public static async Task DeleteAsync(string path)
        {
            using (await SendAsync(HttpMethod.Delete, path, null, true)) { }
        }

        public static void ClearSession()
        {
            AccessToken = null;
            UserName = null;
            Role = null;
        }

        private static async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object body, bool authorized)
        {
            using (var request = new HttpRequestMessage(method, path))
            {
                if (authorized && !String.IsNullOrWhiteSpace(AccessToken))
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
                if (body != null)
                    request.Content = new StringContent(Json.Serialize(body), Encoding.UTF8, "application/json");

                HttpResponseMessage response;
                try { response = await Client.SendAsync(request); }
                catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
                {
                    throw new InvalidOperationException("Không kết nối được backend tại " + Client.BaseAddress + ". Hãy chạy Supermarket.Api bằng IIS Express và kiểm tra BackendBaseUrl.", ex);
                }

                if (!response.IsSuccessStatusCode)
                {
                    var responseText = await response.Content.ReadAsStringAsync();
                    string message = responseText;
                    try
                    {
                        var error = Json.Deserialize<ApiErrorResponse>(responseText);
                        if (error != null)
                            message = error.message ?? error.Message ?? error.exceptionMessage ?? responseText;
                    }
                    catch { }
                    response.Dispose();
                    throw new InvalidOperationException("API trả về " + (int)response.StatusCode + ": " + message);
                }
                return response;
            }
        }

        public static string UrlEncode(string value)
        {
            return Uri.EscapeDataString(value ?? String.Empty);
        }

        public static string AskForPassword(IWin32Window owner)
        {
            using (var dialog = new Form { Text = "Mật khẩu tạm cho tài khoản", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, Width = 390, Height = 150, MinimizeBox = false, MaximizeBox = false })
            using (var input = new TextBox { Left = 16, Top = 18, Width = 340, UseSystemPasswordChar = true })
            using (var save = new Button { Text = "Tiếp tục", Left = 266, Top = 56, Width = 90, DialogResult = DialogResult.OK })
            using (var cancel = new Button { Text = "Hủy", Left = 166, Top = 56, Width = 90, DialogResult = DialogResult.Cancel })
            {
                dialog.Controls.Add(input);
                dialog.Controls.Add(save);
                dialog.Controls.Add(cancel);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;
                return dialog.ShowDialog(owner) == DialogResult.OK ? input.Text : null;
            }
        }

        public static void AttachNavigation(Form form)
        {
            form.FormClosed += (sender, args) => { if (!String.IsNullOrEmpty(AccessToken)) Application.Exit(); };
            foreach (Control control in Descendants(form))
            {
                string target = NavigationTarget(control.Name, control.Text);
                if (target == null) continue;
                control.Cursor = Cursors.Hand;
                control.Click += (sender, args) =>
                {
                    Form next = CreateForm(target);
                    if (next == null || next.GetType() == form.GetType()) return;
                    next.Show();
                    form.Hide();
                };
            }
        }

        private static IEnumerable<Control> Descendants(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (var nested in Descendants(child)) yield return nested;
            }
        }

        private static string NavigationTarget(string name, string text)
        {
            string n = (name ?? String.Empty).ToLowerInvariant();
            string t = (text ?? String.Empty).ToLowerInvariant();
            if (n.Contains("dashboard") || t.Trim().Contains("dashboard")) return "dashboard";
            if (n.Contains("notification") || t.Contains("notification")) return "notifications";
            if (n.Contains("supplier") || t.Contains("suppliers")) return "suppliers";
            if (n.Contains("product") || t.Contains("products")) return "products";
            if (n.Contains("sales") || t.Trim() == "sales") return "sales";
            if (n.Contains("user") || t.Trim() == "users") return "users";
            if (n.Contains("pos") || t.Contains("point of sale")) return "pos";
            return null;
        }

        private static Form CreateForm(string target)
        {
            switch (target)
            {
                case "dashboard": return new Dashboard();
                case "notifications": return new notifications();
                case "suppliers": return new Suppliers();
                case "products": return new Product();
                case "sales": return new Sales();
                case "users": return new users();
                case "pos": return new POS();
                default: return null;
            }
        }
    }
}