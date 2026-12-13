using System.Collections;
using System.Globalization;
using System.Windows.Forms;

namespace TTDAuto;

public class ColumnSorter : IComparer
{
	private int sortColumn;

	private SortOrder sortOrder;

	private Comparer listViewItemComparer;

	public int SortColumn
	{
		get
		{
			return sortColumn;
		}
		set
		{
			sortColumn = value;
		}
	}

	public SortOrder Order
	{
		get
		{
			return sortOrder;
		}
		set
		{
			sortOrder = value;
		}
	}

	public ColumnSorter()
	{
		sortColumn = 0;
		sortOrder = SortOrder.None;
		listViewItemComparer = new Comparer(CultureInfo.CurrentUICulture);
	}

	public int Compare(object x, object y)
	{
		try
		{
			ListViewItem listViewItem = (ListViewItem)x;
			ListViewItem listViewItem2 = (ListViewItem)y;
			int num = ((listViewItem.SubItems[sortColumn].Tag == null || listViewItem2.SubItems[sortColumn].Tag == null) ? listViewItemComparer.Compare(listViewItem.SubItems[sortColumn].Text, listViewItem2.SubItems[sortColumn].Text) : listViewItemComparer.Compare(listViewItem.SubItems[sortColumn].Tag, listViewItem2.SubItems[sortColumn].Tag));
			if (sortOrder == SortOrder.Ascending)
			{
				return num;
			}
			if (sortOrder == SortOrder.Descending)
			{
				return -num;
			}
			return 0;
		}
		catch
		{
			return 0;
		}
	}
}
