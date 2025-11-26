using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Bloom {

    public enum BloomPattern {
        Cross,
        BottomLeftSquare,
        Column,
        DoubleColumn,
        Single,
        SmallCone,
        ThreeRow,
        All,
        Enemies,
    }

    public static class BloomUIGetter {

        public static VisualTreeAsset GetUIElement(BloomPattern type) {

            switch (type) {

                case BloomPattern.Single:
                    return Resources.Load<VisualTreeAsset>("SingleElement");
                case BloomPattern.Column:
                    return Resources.Load<VisualTreeAsset>("Column");
                case BloomPattern.BottomLeftSquare:
                    return Resources.Load<VisualTreeAsset>("BottomLeftSquare");
                default:
                    Debug.LogError("Type " + type + " not accounted for in BloomUIGetter");
                    return Resources.Load<VisualTreeAsset>("SingleElement");
            }
        }
    }

    // All functions return true if target will be hit based on origin location
    public static class BloomPatternTranslator
    {
        public static bool Cross(int origin, int target) {

            (int, int) originCoord = coordinate_translation(origin);
            (int, int) targetCoord = coordinate_translation(target);

            // Same row but one to the left or right
            if (originCoord.Item1 == targetCoord.Item1) {

                if (originCoord.Item2 + 1 >= targetCoord.Item2 && originCoord.Item2 - 1 <= targetCoord.Item2) {

                    return true;
                }
            }

            // Same column but one above or below the origin

            if ((originCoord.Item2 == targetCoord.Item2) && (originCoord.Item1 - 1 == targetCoord.Item1 || originCoord.Item1 + 1 == targetCoord.Item1)) {

                return true;
            }
        
            return false;
        }

        // Square pattern where origin is in the bottom left of the square
        public static bool BottomLeftSquare(int origin, int target) {
            
            (int, int) originCoord = coordinate_translation(origin);
            (int, int) targetCoord = coordinate_translation(target);

            if (originCoord.Item1 == targetCoord.Item1 || originCoord.Item1 - 1 == targetCoord.Item1) {

                if (originCoord.Item2 == targetCoord.Item2 || originCoord.Item2 - 1 == targetCoord.Item2) {
                    
                    return true;
                }
            }

            return false;
        }

        public static bool Column(int origin, int target) {

            (int, int) originCoord = coordinate_translation(origin);
            (int, int) targetCoord = coordinate_translation(target);

            if (originCoord.Item2 == targetCoord.Item2) {

                return true;
            }

            return false;
        }

        public static bool DoubleColumn(int origin, int target) {

            (int, int) originCoord = coordinate_translation(origin);
            (int, int) targetCoord = coordinate_translation(target);

            if (targetCoord.Item2 <= originCoord.Item2 && targetCoord.Item2 >= originCoord.Item2 - 1) {

                return true;
            }

            return false;
        }

        public static bool Single(int origin, int target) {

            if (origin == target) {

                return true;
            }

            return false;
        }

        public static bool SmallCone(int origin, int target) {

            (int, int) originCoord = coordinate_translation(origin);
            (int, int) targetCoord = coordinate_translation(target);

            if (origin == target) {

                return true;
            } 

            if (originCoord.Item2 - 1 == targetCoord.Item2 && targetCoord.Item1 <= originCoord.Item1 + 1 && targetCoord.Item1 >= originCoord.Item1 - 1) {

                return true;
            }

            return false;
        }

        public static bool ThreeRow(int origin, int target) {

            (int, int) originCoord = coordinate_translation(origin);
            (int, int) targetCoord = coordinate_translation(target);
            
            if (originCoord.Item1 == targetCoord.Item1) {
                
                if (originCoord.Item2 >= targetCoord.Item2 && originCoord.Item2 - 2 <= targetCoord.Item2) {

                    return true;
                }
            }
            return false;
        }

        public static bool All(int origin, int target) {

            return true;
        }

        public static bool Enemies(int origin, int target) {

            (int, int) targetCoord = coordinate_translation(target);

            if (targetCoord.Item2 < 0) {

                return true;
            }

            return false;
        }

        public static int GetCoordinateTransformation(int toTransform, int rowTransformation, int columnTransformation) {

            (int,int) coordinate = coordinate_translation(toTransform);

            coordinate.Item1 += rowTransformation;
            coordinate.Item2 += columnTransformation;

            return reverse_coordinate_translation(coordinate);
        }

        // Does not work for self targets, since that is a trivial case
        // behind row decides whether can hit row right behind them
        // Back row determines if they can hit back row.
        public static bool IsValidTarget(int origin, int charSlot, SkillData data) {

            (int, int) originCoords = coordinate_translation(origin);
            (int, int) charCoords = coordinate_translation(charSlot);

            int horizontalDistance = charCoords.Item2 - originCoords.Item2;
            int verticalDistance = originCoords.Item1 - charCoords.Item1;

            bool withinHorizontalRange = (horizontalDistance >= data.distanceMin && horizontalDistance <= data.distanceMax);
            bool withinVerticalRange = (verticalDistance >= (-1) * data.down && verticalDistance <= data.up);

            if (withinHorizontalRange && withinVerticalRange) {

                return true;
            }

            if (withinVerticalRange && data.behindRow && horizontalDistance == -1) {

                return true;
            }

            if (withinVerticalRange && data.backRow && horizontalDistance == -2 ) {

                return true;
            }

            return false;
        }

        // Targetting goes in the other direction for enemies
        public static bool IsValidTargetEnemyVersion(int origin, int charSlot, SkillData data) {

            (int, int) originCoords = coordinate_translation(origin);
            (int, int) charCoords = coordinate_translation(charSlot);

            int horizontalDistance = originCoords.Item2 - charCoords.Item2;
            int verticalDistance = originCoords.Item1 - charCoords.Item1;

            bool withinHorizontalRange = (horizontalDistance >= data.distanceMin && horizontalDistance <= data.distanceMax);
            bool withinVerticalRange = (verticalDistance >= (-1) * data.down && verticalDistance <= data.up);

            if (withinHorizontalRange && withinVerticalRange) {

                return true;
            }

             if (withinVerticalRange && data.behindRow && horizontalDistance == -1) {

                return true;
            }

            if (withinVerticalRange && data.backRow && horizontalDistance == -2 ) {

                return true;
            }

            return false;
        }

        /*
        Columns go 2, 1, 0, -1, -2, -3
        with 0 being the front line of the player party
        Rows go 
        0,
        1,
        2,
        */
        // Returns (row, column)
        public static (int, int) coordinate_translation(int slotNumber) {

            switch (slotNumber) {

                case 0 : return (0,0);
                case 1 : return (1,0);
                case 2 : return (0,1);
                case 3 : return (1,1);

                case -1 : return (0,-1);
                case -2 : return (1,-1);
                case -3 : return (0,-2);
                case -4 : return (1,-2);
                
                /* OLD CODE
                case 0 : return (0,0);
                case 1 : return (1,0);
                case 2 : return (2,0);
                case 3 : return (0,1);
                case 4 : return (1,1);
                case 5 : return (2,1);
                case 6 : return (0,2);
                case 7 : return (1,2);
                case 8 : return (2,2);

                case -1 : return (0,-1);
                case -2 : return (1,-1);
                case -3 : return (2,-1);
                case -4 : return (0,-2);
                case -5 : return (1,-2);
                case -6 : return (2,-2);
                case -7 : return (0,-3);
                case -8 : return (1,-3);
                case -9 : return (2,-3);
                */
                default: return (0,0);
            }
        }

        private static int reverse_coordinate_translation((int, int) coordinate) {

            switch (coordinate) {

                case (0,0): return 0;
                case (1,0): return 1;
                case (2,0): return 2;
                case (0,1): return 3;
                case (1,1): return 4;
                case (2,1): return 5;
                case (0,2): return 6;
                case (1,2): return 7;
                case (2,2): return 8;

                case (0,-1): return -1;
                case (1,-1): return -2;
                case (2,-1): return -3;
                case (0,-2): return -4;
                case (1,-2): return -5;
                case (2,-2): return -6;
                case (0,-3): return -7;
                case (1,-3): return -8;
                case (2,-3): return -9;

                // Used as a flag for the coordinate is outside
                default: return -10;
            }
        }
    }
}