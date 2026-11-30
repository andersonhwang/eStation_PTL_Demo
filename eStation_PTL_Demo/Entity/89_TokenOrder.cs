using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eStation_PTL_Demo.Enumerator;

namespace eStation_PTL_Demo.Entity
{
    internal class TokenOrder : SequenceEntity
    {
        /// <summary>
        /// LED light flashing times
        /// </summary>
        public int Time { get; set; } = 1;

        /// <summary>
        /// Order items
        /// </summary>
        public OrderItem[] Items { get; set; } = [];

        /// <summary>
        /// Default constructor
        /// </summary>
        public TokenOrder() => Code = 0x89;
    }

    /// <summary>
    /// Ptl order item
    /// </summary>
    internal class TokenOrderItem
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
        /// Token, 0, 1~254, 255
        /// </summary>
        public int Token { get; set; } = 0;
    }
}
