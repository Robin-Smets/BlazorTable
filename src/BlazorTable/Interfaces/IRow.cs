namespace BlazorTable.Interfaces
{
    /// <summary>
    /// BlazorTable Interface
    /// </summary>
    public interface IRow<T>
    {
        /// <summary>
        /// Is the parent of a visible group (i.e. a collapsable subsection)
        /// </summary>
        bool IsVisibleGroupParent { get; set; }
        /// <summary>
        /// Is the Row expanded
        /// </summary>
        bool IsExpanded { get; set; }
        /// <summary>
        /// Is the row expandable
        /// </summary>
        bool IsExpandable { get; set; } 
        /// <summary>
        /// Is the Row selected
        /// </summary>
        bool IsSelected { get; set; }
        /// <summary>
        /// Name of the Row
        /// </summary>
        string Name { get; set; }
        /// <summary>
        /// Is the Row visible
        /// </summary>
        bool IsVisible { get; set; }
        /// <summary>
        /// The TreeItem associated with this Row
        /// </summary>
        ITreeItem<T>? TreeItem { get; set; }
    }
}