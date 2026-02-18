using UnityEngine;

namespace ProjectWord.Core
{
    /// <summary>
    /// Data structure to store information about a single Word Cube
    /// </summary>
    [System.Serializable]
    public class CubeData
    {
        [Header("Grid Information")]
        [Tooltip("Position of this cube in the 3D grid (X, Y, Z indices)")]
        public Vector3Int gridPosition;
        
        [Header("Letter Storage")]
        [Tooltip("6 letters, one per face: Front, Back, Left, Right, Top, Bottom")]
        public char[] faceLetters = new char[6];
        
        [Header("State")]
        [Tooltip("Is this cube currently active (solid) or inactive (wireframe)?")]
        public bool isActive;
        
        /// <summary>
        /// Constructor to initialize a new cube at a grid position
        /// </summary>
        /// <param name="position">Grid position (X, Y, Z indices)</param>
        public CubeData(Vector3Int position)
        {
            gridPosition = position;
            isActive = false;
            
            // Initialize all face letters to space character (empty)
            for (int i = 0; i < 6; i++)
            {
                faceLetters[i] = ' ';
            }
        }
        
        /// <summary>
        /// Set a letter on a specific face
        /// </summary>
        /// <param name="face">Which face to set the letter on</param>
        /// <param name="letter">The letter character to set</param>
        public void SetLetter(CubeFace face, char letter)
        {
            faceLetters[(int)face] = char.ToUpper(letter);
        }
        
        /// <summary>
        /// Get the letter from a specific face
        /// </summary>
        /// <param name="face">Which face to get the letter from</param>
        /// <returns>The letter character on that face</returns>
        public char GetLetter(CubeFace face)
        {
            return faceLetters[(int)face];
        }
        
        /// <summary>
        /// Set all 6 face letters at once
        /// </summary>
        /// <param name="letters">Array of 6 characters for each face</param>
        public void SetAllLetters(char[] letters)
        {
            if (letters.Length != 6)
            {
                Debug.LogWarning("CubeData.SetAllLetters: Expected 6 letters, received " + letters.Length);
                return;
            }
            
            for (int i = 0; i < 6; i++)
            {
                faceLetters[i] = char.ToUpper(letters[i]);
            }
        }
        
        /// <summary>
        /// Assign random letters to all faces (useful for testing/prototyping)
        /// </summary>
        public void AssignRandomLetters()
        {
            for (int i = 0; i < 6; i++)
            {
                // Random letter A-Z
                faceLetters[i] = (char)Random.Range('A', 'Z' + 1);
            }
        }
        
        /// <summary>
        /// Get a string representation of this cube's data
        /// </summary>
        public override string ToString()
        {
            return $"Cube[{gridPosition.x},{gridPosition.y},{gridPosition.z}] " +
                   $"Active:{isActive} " +
                   $"Letters:[{string.Join(",", faceLetters)}]";
        }
    }
    
    /// <summary>
    /// Enum representing the 6 faces of a cube
    /// Order matches Unity's standard cube orientation
    /// </summary>
    public enum CubeFace
    {
        Front = 0,   // Forward direction (Z+) - facing camera in initial view
        Back = 1,    // Backward direction (Z-)
        Left = 2,    // Left direction (X-)
        Right = 3,   // Right direction (X+)
        Top = 4,     // Up direction (Y+)
        Bottom = 5   // Down direction (Y-)
    }
}
