using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Xbim.Ifc2x3;
using Xbim.Ifc2x3.PresentationOrganizationResource;
using Xbim.IO.Memory;
using System.Linq;
using Xbim.Common;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

using IfcNullStyle = Xbim.Ifc2x3.PresentationAppearanceResource.IfcNullStyle;
using IfcNullStyleEnum = Xbim.Ifc2x3.PresentationAppearanceResource.IfcNullStyleEnum;

namespace Xbim.Essentials.Tests
{
    [TestClass]
    public class NullStyleTests
    {
        private static readonly IEntityFactory ef = new EntityFactoryIfc2x3();
        [TestMethod]
        public void SerializationTest()
        {
            var model = new MemoryModel(ef);
            using (var txn = model.BeginTransaction("Null style"))
            {
                model.Instances.New<IfcPresentationLayerWithStyle>(ls => ls.LayerStyles.Add(new IfcNullStyle()));
                txn.Commit();
                using (var fileStream = new StreamWriter("NullStyle.ifc"))
                {
                    model.SaveAsStep21(fileStream);
                }
            }

            model = new MemoryModel(ef);
            model.LoadStep21("NullStyle.ifc");
            var style = model.Instances.FirstOrDefault<IfcPresentationLayerWithStyle>();
            var nStyle = style.LayerStyles.FirstOrDefault();

            Assert.IsTrue(nStyle is IfcNullStyle);
            Assert.IsTrue(((IfcNullStyle)nStyle).Value is IfcNullStyleEnum);
            Assert.IsTrue((IfcNullStyleEnum)(((IfcNullStyle)nStyle).Value) == IfcNullStyleEnum.NULL);
        }

        [TestMethod]
        [DataRow("C_OMS_FM_GEN_DRE_1100_Sporv prosjektert anlegg.ifc")]
        public void PresentationStyleAssignment_FromModel_StyleShouldNotBeNull(string fileName)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 4, FileOptions.Asynchronous | FileOptions.SequentialScan);
            using var model = IfcStore.Open(stream, IO.StorageType.Ifc, IO.XbimModelType.MemoryModel);

            var assignment = model.Instances.OfType<IIfcPresentationStyleAssignment>().FirstOrDefault(e => e.EntityLabel == 38876);

            foreach (var style in assignment.Styles)
            {
                Assert.IsNotInstanceOfType<Xbim.Ifc4.PresentationAppearanceResource.IfcNullStyle>(style);
            }

            assignment = model.Instances.OfType<IIfcPresentationStyleAssignment>().FirstOrDefault(e => e.EntityLabel == 42822);

            foreach (var style in assignment.Styles)
            {
                Assert.IsNotInstanceOfType<Xbim.Ifc4.PresentationAppearanceResource.IfcNullStyle>(style);
            }
        }
    }
}
