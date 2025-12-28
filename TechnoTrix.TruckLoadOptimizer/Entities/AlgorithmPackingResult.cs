using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using TechnoTrix.ContainerPacking.Utilities;

namespace TechnoTrix.ContainerPacking.Entities
{
    [DataContract]
    public class AlgorithmPackingResult
    {
        #region Constructors

        public AlgorithmPackingResult()
        {
            File.AppendAllText(@"c:\Truck_Load_Optimizer\ActivityTracker.txt", "\n" + Convert.ToString(ExcelUtlity.activityTrackerId++) + "\n public AlgorithmPackingResult() \n\n");

            this.PackedItems = new List<Item>();
            this.UnpackedItems = new List<Item>();
            this.TotalPackedItems = 0;
            this.TotalUnpackedItems = 0;

        }

        #endregion Constructors

        #region Public Properties

        [DataMember]
        public int AlgorithmID { get; set; }

        [DataMember]
        public string AlgorithmName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether all of the items are packed in the container.
        /// </summary>
        /// <value>
        /// True if all the items are packed in the container; otherwise, false.
        /// </value>
        [DataMember]
        public bool IsCompletePack { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether weight limit of container is reached or not.
        /// </summary>
        /// <value>
        /// True if all the items are packed in the container exceeded limit; otherwise, false.
        /// </value>
        [DataMember]
        public bool IsWeightLimitReached { get; set; }

        /// <summary>
        /// Gets or sets the list of packed items.
        /// </summary>
        /// <value>
        /// The list of packed items.
        /// </value>
        [DataMember]
        public List<Item> PackedItems { get; set; }

        /// <summary>
        /// Gets or sets the elapsed pack time in milliseconds.
        /// </summary>
        /// <value>
        /// The elapsed pack time in milliseconds.
        /// </value>
        [DataMember]
        public int TotalPackedItems { get; set; }

        /// <summary>
        /// Gets or sets the elapsed pack time in milliseconds.
        /// </summary>
        /// <value>
        /// The elapsed pack time in milliseconds.
        /// </value>
        [DataMember]
        public long PackTimeInMilliseconds { get; set; }

        /// <summary>
        /// Gets or sets the percent of container volume packed.
        /// </summary>
        /// <value>
        /// The percent of container volume packed.
        /// </value>
        [DataMember]
        public decimal PercentContainerVolumePacked { get; set; }

        /// <summary>
        /// Gets or sets the percent of item volume packed.
        /// </summary>
        /// <value>
        /// The percent of item volume packed.
        /// </value>
        [DataMember]
        public decimal PercentItemVolumePacked { get; set; }

        /// <summary>
        /// Gets or sets the list of unpacked items.
        /// </summary>
        /// <value>
        /// The list of unpacked items.
        /// </value>
        [DataMember]
        public List<Item> UnpackedItems { get; set; }

        /// <summary>
        /// Gets or sets the list of unpacked items.
        /// </summary>
        /// <value>
        /// The list of unpacked items.
        /// </value>
        [DataMember]
        public int TotalUnpackedItems { get; set; }


        /// <summary>
        /// TotalWeightage of Items packed
        /// </summary>
        [DataMember]
        public double TotalWeightage { get; set; }

        

        /// <summary>
        /// TotalWeightageUnpackedItems of Items un-packed
        /// </summary>
        [DataMember]
        public double TotalWeightageUnpackedItems { get; set; }


        #endregion Public Properties
    }
}
