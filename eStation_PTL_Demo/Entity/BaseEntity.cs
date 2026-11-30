namespace eStation_PTL_Demo.Entity
{
    /// <summary>
    /// Entity base
    /// </summary>
    public class BaseEntity
    {
        /// <summary>
        /// Code
        /// </summary>
        public int Code { get; set; } = 0;
        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; } = string.Empty;
    }

    /// <summary>
    /// Sequence entity base
    /// </summary>
    public class SequenceEntity : BaseEntity
    {
        /// <summary>
        /// Sequence
        /// </summary>
        public int Sequence { get; set; } = 0;
    }
}
