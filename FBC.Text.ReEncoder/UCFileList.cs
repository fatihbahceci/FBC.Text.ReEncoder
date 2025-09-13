using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FBC.Text.ReEncoder
{
    public partial class UCFileList : UserControl
    {
        public UCFileList()
        {
            InitializeComponent();
            lvFileList.View = View.Details;
            lvFileList.FullRowSelect = true;
            lvFileList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
        }
        public event EventHandler? SelectedItemsChanged
        {
            add { lvFileList.SelectedIndexChanged += value; }
            remove { lvFileList.SelectedIndexChanged -= value; }
        }
        public bool MultiSelect
        {
            get => lvFileList.MultiSelect;
            set => lvFileList.MultiSelect = value;
        }
        public void AddFile(string filePath, bool resizeColumns = true)
        {
            var item = new ListViewItem(new[]
            {
                Path.GetFileName(filePath),
                Path.GetDirectoryName(filePath) ?? string.Empty,
            });
            item.Tag = filePath;
            lvFileList.Items.Add(item);
            if (resizeColumns)
            {
                lvFileList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            }
        }
        public void AddFiles(IEnumerable<string> filePaths)
        {
            this.SuspendLayout();
            try
            {
                foreach (var filePath in filePaths)
                {
                    AddFile(filePath, false);
                }

            }
            finally
            {
                this.ResumeLayout();
            }
            lvFileList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
        }
        public void ClearFiles()
        {
            lvFileList.Items.Clear();
        }
        public void RemoveSelectedFiles()
        {
            foreach (ListViewItem selectedItem in lvFileList.SelectedItems)
            {
                lvFileList.Items.Remove(selectedItem);
            }
        }

        public int SelectedItemCount => lvFileList.SelectedItems.Count;
        public int FileCount => lvFileList.Items.Count;
        public List<string> GetFiles()
        {
            return lvFileList.Items.Cast<ListViewItem>().Select(i => i.Tag as string ?? string.Empty).ToList();
        }
        public List<string> GetSelectedFileList()
        {
            return lvFileList.SelectedItems?.Cast<ListViewItem>().Select(i => i.Tag as string ?? string.Empty).ToList() ?? new List<string>();
        }
        public string? GetFirstSelectedFile()
        {
            return GetSelectedFileList()?.FirstOrDefault();
        }

        internal void SetFiles(List<string> list)
        {
            ClearFiles();
            AddFiles(list);
        }
    }
}
