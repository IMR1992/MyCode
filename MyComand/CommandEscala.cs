#region Namespaces
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

#endregion

namespace MyComand
{
    [Transaction(TransactionMode.Manual)]
    public class CommandEscala : IExternalCommand
    {
        public Result Execute(
          ExternalCommandData commandData,
          ref string message,
          ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Application app = uiapp.Application;
            Document doc = uidoc.Document;

            // Access current selection
            Element selectElement = doc.GetElement(uidoc.Selection.PickObject(ObjectType.Element));

            FamilyInstance familyInstance = (FamilyInstance)selectElement;

           
            

            Selection sel = uidoc.Selection;

            GetSubAndSuperComponents(familyInstance);

            
            
            //TaskDialog.Show("Hola", Salida);



            // Retrieve elements from database
            /*
            FilteredElementCollector col
              = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .OfCategory(BuiltInCategory.INVALID)
                .OfClass(typeof(Wall));

            // Filtered element collector is iterable

            foreach (Element e in col)
            {
                Debug.Print(e.Name);
            }

            // Modify document within a transaction

            using (Transaction tx = new Transaction(doc))
            {
                tx.Start("Transaction Name");
                tx.Commit();
            }
            */

         
            return Result.Succeeded;
        }
        /*
        public List<FamilySymbol> GetNestedFamilySymbols(FamilyInstance mainFamilyInstance, Document doc)
        {
            List<FamilySymbol> nestedSymbols = new List<FamilySymbol>();

            // Obtener el documento del tipo de familia anidada si está cargada como subcomponente
            ICollection<ElementId> subComponents = mainFamilyInstance.GetSubComponentIds();

            foreach (ElementId id in subComponents)
            {
                Element elem = doc.GetElement(id);
                if (elem is FamilyInstance nestedInstance)
                {
                    FamilySymbol symbol = nestedInstance.Symbol;
                    nestedSymbols.Add(symbol);
                }
            }

            return nestedSymbols;
        }
        */

        public void GetSubAndSuperComponents(FamilyInstance familyInstance)
        {
            ICollection<ElementId> subElemSet = familyInstance.GetSubComponentIds();
            if (subElemSet != null)
            {
                string subElems = "";
                foreach (Autodesk.Revit.DB.ElementId ee in subElemSet)
                {
                    FamilyInstance f = familyInstance.Document.GetElement(ee) as FamilyInstance;
                    subElems = subElems + f.Name + "\n";
                }
                TaskDialog.Show("Revit", "Subcomponent count = " + subElemSet.Count + "\n" + subElems);
            }
            FamilyInstance super = familyInstance.SuperComponent as FamilyInstance;
            if (super != null)
            {
                TaskDialog.Show("Revit", "SUPER component: " + super.Name);
            }
        }
    }







}




