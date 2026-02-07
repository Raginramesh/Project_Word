using UnityEngine;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// Configuration for a single grid (rows and columns)
    /// </summary>
    [System.Serializable]
    public class GridConfig
    {
        [Tooltip("Number of rows in this grid")]
        public int Rows = 1;
        
        [Tooltip("Number of columns in this grid")]
        public int Columns = 5;
        
        public GridConfig() { }
        
        public GridConfig(int rows, int columns)
        {
            Rows = rows;
            Columns = columns;
        }
        
        /// <summary>
        /// Total number of slots in this grid
        /// </summary>
        public int TotalSlots => Rows * Columns;
    }
}
