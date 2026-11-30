namespace eStation_PTL_Demo.Entity
{
    /// <summary>
    /// Bind
    /// </summary>
    public class Bind : SequenceEntity
    {
        /// <summary>
        /// Items
        /// </summary>
        public BindItem[] Items { get; set; } = [];

        /// <summary>
        /// Default constructor
        /// </summary>
        public Bind() => Code = 0x85;
    }

    /// <summary>
    /// Bind item
    /// </summary>
    public class BindItem
    {
        /// <summary>
        /// Tag ID
        /// </summary>
        public string TagID { get; set; } = string.Empty;

        /// <summary>
        /// Group
        /// </summary>
        public byte Group { get; set; } = 0xFF;
    }
}