using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shopmanagement
{
    public partial class notifications : Form
    {
        public notifications()
        {
            InitializeComponent();
            Load += async (sender, args) => await LoadNotificationsAsync(false);
            btnAll.Click += async (sender, args) => await MarkAllReadAsync();
            btnUnread.Click += async (sender, args) => await LoadNotificationsAsync(true);
            dataGridView1.CellDoubleClick += async (sender, args) => await MarkSelectedReadAsync();
            BackendApiClient.AttachNavigation(this);
        }

        private async Task LoadNotificationsAsync(bool unreadOnly)
        {
            try { dataGridView1.DataSource = await BackendApiClient.GetListAsync<NotificationModel>("notifications" + (unreadOnly ? "?unreadOnly=true" : "")); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private async Task MarkSelectedReadAsync()
        {
            if (dataGridView1.CurrentRow == null) return;
            var row = dataGridView1.CurrentRow.DataBoundItem as NotificationModel;
            if (row == null) return;
            var id = row.notification_id;
            try { await BackendApiClient.PutAsync("notifications/" + id + "/read"); await LoadNotificationsAsync(false); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async Task MarkAllReadAsync()
        {
            try { await BackendApiClient.PutAsync("notifications/read-all"); await LoadNotificationsAsync(false); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        
    }
}
