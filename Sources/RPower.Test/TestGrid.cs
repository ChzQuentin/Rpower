using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestGrid
    {
        [Fact]
        public void IsColumnFull_ColumnIsFull_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();
            int col = 2;
            // On place un pion sur la ligne la plus haute index 5
            grid.Pawns[col, Grid.ROWS - 1] = new Pawn(Color.RED);

            // Act
            bool isFull = grid.IsColumnFull(col);

            // Assert
            Assert.True(isFull);
        }

        [Fact]
        public void IsColumnFull_ColumnIsEmpty_ReturnsFalse()
        {
            // Arrange
            var grid = new Grid();
            int col = 2;

            // Act
            bool isFull = grid.IsColumnFull(col);

            // Assert
            Assert.False(isFull);
        }

        [Fact]
        public void BlockColumn_WhenCalled_BlocksTheSpecifiedColumn()
        {
            // Arrange
            var grid = new Grid();
            int col = 4;

            // Act
            grid.BlockColumn(col);

            // Assert
            Assert.True(grid.IsColumnBlocked(col));
        }

        [Fact]
        public void ResetBlockedColumns_ColumnsAreBlocked_UnblocksAllColumns()
        {
            // Arrange
            var grid = new Grid();
            grid.BlockColumn(0);
            grid.BlockColumn(1);

            // Act
            grid.ResetBlockedColumns();

            // Assert
            for (int i = 0; i < Grid.COLUMNS; i++)
            {
                Assert.False(grid.IsColumnBlocked(i));
            }
        }
        [Fact]
        public void IsGridFull_AllColumnsAreEitherFullOrBlocked_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();

            // On remplit les 4 premières colonnes
            for (int col = 0; col < 4; col++)
            {
                grid.Pawns[col, Grid.ROWS - 1] = new Pawn(Color.RED);
            }
            // On bloque les 3 colonnes restantes
            for (int col = 4; col < Grid.COLUMNS; col++)
            {
                grid.BlockColumn(col);
            }

            // Act
            bool isGridFull = grid.IsGridFull();

            // Assert
            Assert.True(isGridFull);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(20)]
        public void IsColumnFull_InvalidColumnIndex_ThrowsIndexOutOfRangeException(int invalidCol)
        {
            // Arrange
            var grid = new Grid();

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => grid.IsColumnFull(invalidCol));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(20)]
        public void IsColumnBlocked_InvalidColumnIndex_ThrowsKeyNotFoundException(int invalidCol)
        {
            // Arrange
            var grid = new Grid();

            // Act & Assert
            // blockedColumns étant un Dictionary<int, bool>, chercher une clé inexistante lève un KeyNotFoundException
            Assert.Throws<KeyNotFoundException>(() => grid.IsColumnBlocked(invalidCol));
        }
    }
}
