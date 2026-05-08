using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ETicaretSiparisTakip.Helpers
{
    public static class GridViewHelper
    {
        public static void ApplyHeaders(DataGridView gridView, Dictionary<string, string> headers)
        {
            foreach (DataGridViewColumn column in gridView.Columns)
            {
                string columnKey = string.IsNullOrEmpty(column.DataPropertyName)
                    ? column.Name
                    : column.DataPropertyName;

                foreach (KeyValuePair<string, string> header in headers)
                {
                    if (string.Equals(columnKey, header.Key, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(column.Name, header.Key, StringComparison.OrdinalIgnoreCase))
                    {
                        column.HeaderText = header.Value;
                        break;
                    }
                }
            }
        }
    }
}
