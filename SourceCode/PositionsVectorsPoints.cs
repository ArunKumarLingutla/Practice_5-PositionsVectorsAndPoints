using NXOpen;
using NXOpen.UF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static NXOpen.UF.UFGdt;

namespace PositionsVectorsPoints
{
    public class PositionsVectorsPoints
    {
        //class members
        private static NXOpen.Session theSession = null;
        private static NXOpen.UF.UFSession theUFSession = null;
        private static NXOpen.UI theUI = null;

        public static void Main(string[] args)
        {
            try
            {
                theSession = Session.GetSession();
                theUFSession = NXOpen.UF.UFSession.GetUFSession();
                theUI = NXOpen.UI.GetUI();
                NXOpen.Part workPart = theSession.Parts.Work;
                NXOpen.Part displayPart = theSession.Parts.Display;
                ProjectSetUp.InitializeTool();

                //Get WCS from work part
                CoordinateSystem workCoordinateSystem =workPart.WCS.CoordinateSystem;
                Matrix3x3 orientation = workCoordinateSystem.Orientation.Element;

                Point3d origin = workCoordinateSystem.Origin;
                Vector3d xAxis = new Vector3d(orientation.Xx, orientation.Xy, orientation.Xz);
                Vector3d yAxis = new Vector3d(orientation.Yx, orientation.Yy, orientation.Yz);
                Vector3d zAxis = new Vector3d(orientation.Zx, orientation.Zy, orientation.Zz);

                theUFSession.Vec3.IsPerpendicular(new double[] { xAxis.X, xAxis.Y, xAxis.Z }, new double[] { yAxis.X, yAxis.Y, yAxis.Z }, 0, out int isPerpendicular);

                theUI.NXMessageBox.Show("IsPerpendicular", NXMessageBox.DialogType.Information, "WCS Origin: " + origin.ToString() +
                    "\nX Axis: " + xAxis.ToString() +
                    "\nY Axis: " + yAxis.ToString() +
                    "\nZ Axis: " + zAxis.ToString() +
                    "\nAre X and Y axis Perpendicular? : " + (isPerpendicular==1?"Yes":"No"));
            }
            catch (Exception)
            {
                NXLogger.Instance.Dispose();
            }
        }

        public static int GetUnloadOption(string arg)
        {
            //return System.Convert.ToInt32(Session.LibraryUnloadOption.Explicitly);
            return System.Convert.ToInt32(Session.LibraryUnloadOption.Immediately);
            // return System.Convert.ToInt32(Session.LibraryUnloadOption.AtTermination);
        }

        //------------------------------------------------------------------------------
        // Following method cleanup any housekeeping chores that may be needed.
        // This method is automatically called by NX.
        //------------------------------------------------------------------------------
        public static void UnloadLibrary(string arg)
        {
            try
            {
                //---- Enter your code here -----
            }
            catch (Exception ex)
            {
                //---- Enter your exception handling code here -----
                theUI.NXMessageBox.Show("Main", NXMessageBox.DialogType.Error, ex.ToString());
            }
        }
    }
}
/*
 * Creating a point in nxutilities
 * Get WCS, X,Y,Z axis, origin and orientation matrix from work part
 * Helpful UF Functions for Vectors:
        UF Function(Reference)       Description
        UF_VEC3_dot	                 Calculates the scalar dot product.
        UF_VEC3_cross	             Calculates the vector cross product.
        UF_VEC3_angle_between	     Calculates the unsigned angle (in radians).
        UF_VEC3_unitize	             Returns a unit vector (length = 1).
        UF_VEC3_is_parallel	         Checks if vectors are parallel.
        UF_VEC3_is_perpendicular	 Checks if vectors are perpendicular.
*/