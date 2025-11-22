using NXOpen;
using NXOpen.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PositionsVectorsPoints
{
    public class NXUtilities
    {
        /// <summary>
        /// Converts an NXOpen.Tag to its corresponding TaggedObject instance, later convert or cast to specific types if needed like -- Point nxPoint = (Point)obj;.
        /// </summary>
        /// <remarks>This method uses the NXObjectManager to retrieve the object associated with the given
        /// tag.  Ensure that the tag is valid and corresponds to an existing object in the NXOpen
        /// environment.</remarks>
        /// <param name="tag">The tag representing the object to be retrieved.</param>
        /// <returns>The <see cref="TaggedObject"/> associated with the specified tag, or <see langword="null"/> if the tag does
        /// not correspond to a valid object.</returns>
        public static TaggedObject ConvertTagToObject(NXOpen.Tag tag)
        {
            TaggedObject obj = NXOpen.Utilities.NXObjectManager.Get(tag);
            return obj;

            //
        }

        /// <summary>
        /// Creates a Point feature at the specified coordinates (x, y, z) in the current work part using Builder pattern.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="z"></param>
        /// <returns></returns>
        public static Point CreatePointAsFeature(double x, double y, double z)
        {
            NXOpen.Features.Feature nullNXOpen_Features_Feature = null;
            NXOpen.Features.PointFeatureBuilder pointFeatureBuilder1 = NXOpen.Session.GetSession().Parts.Work.BaseFeatures.CreatePointFeatureBuilder(nullNXOpen_Features_Feature);


            // Create Point3d (temporary positions)
            Point3d p1 = new Point3d(x, y, z);
            //Add this to builder
            pointFeatureBuilder1.Point = NXOpen.Session.GetSession().Parts.Work.Points.CreatePoint(p1);
            NXOpen.NXObject nXObject1 = pointFeatureBuilder1.Commit(); //should be committed to view the point in part navigator and graphics window
            Point point = pointFeatureBuilder1.Point;
            pointFeatureBuilder1.Destroy();

            return point;
        }
    }
}
