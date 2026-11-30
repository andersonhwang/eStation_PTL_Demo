namespace eStation_PTL_Demo.Entity
{
    /// <summary>
    /// Ptl order
    /// </summary>
    internal class SegmentOrder : SequenceEntity
    {
        /// <summary>
        /// LED light flashing times
        /// </summary>
        public int Time { get; set; } = 1;

        /// <summary>
        /// Order items
        /// </summary>
        public SegmentOrderItem[] Items { get; set; } = [];

        /// <summary>
        /// Default constructor
        /// </summary>
        public SegmentOrder() => Code = 0x8A;
    }

    /// <summary>
    /// Ptl order item
    /// </summary>
    internal class SegmentOrderItem
    {
        /// <summary>
        /// Tag ID
        /// </summary>
        public string TagID { get; set; } = "";
        /// <summary>
        /// Beep
        /// </summary>
        public bool Beep { get; set; } = false;
        /// <summary>
        /// Color 0-灭 1-蓝色 2-绿色 3-青色 4-红色 5-紫色 6-黄色 7-白色
        /// </summary>
        public int Color { get; set; } = 0;
        /// <summary>
        /// LED light flashing: True-Yes, False-No
        /// </summary>
        public bool Flashing { get; set; } = true;
        /// <summary>
        /// Segment data: 0x0000~0xFFFF or empty
        /// </summary>
        public string Segments { get; set; } = string.Empty;
    }
}
