/*  Sample: Object Creation
 *
 *  This sample illustrates how to create objects via the Renga API.
 *
 *  Copyright Renga Software LLC, 2025. All rights reserved.
 */

using Renga;
using System;


namespace ObjectCreationPlugin
{
  public class ObjectCreation : Renga.IPlugin
  {
    private Renga.IApplication m_app;
    private readonly List<Renga.ActionEventSource> m_eventSources = new List<Renga.ActionEventSource>();

    private static readonly List<Guid> m_objectsNeedHost =
     [
      EntityTypes.Door,
      EntityTypes.Window,
      EntityTypes.Opening,
      EntityTypes.Hole,
      EntityTypes.ElectricDistributionBoard,
      EntityTypes.LightingFixture,
      EntityTypes.WiringAccessory,
      EntityTypes.Duct,
      EntityTypes.Pipe,
      EntityTypes.ElectricalCircuitLine,
      EntityTypes.DuctAccessory,
      EntityTypes.DuctFitting,
      EntityTypes.PipeAccessory,
      EntityTypes.PipeFitting,
     ];

    private static Dictionary<Guid, IEntityCollection> m_styleCollectionsByEntityType = new Dictionary<Guid, IEntityCollection>();

    private void initStyleCollectionsByEntityType()
    {
      var project = m_app.Project;
      m_styleCollectionsByEntityType.Add(EntityTypes.ElectricDistributionBoard, project.ElectricDistributionBoardStyles);
      m_styleCollectionsByEntityType.Add(EntityTypes.LightingFixture, project.LightingFixtureStyles);
      m_styleCollectionsByEntityType.Add(EntityTypes.WiringAccessory, project.WiringAccessoryStyles);
      m_styleCollectionsByEntityType.Add(EntityTypes.Equipment, project.EquipmentStyles);
      m_styleCollectionsByEntityType.Add(EntityTypes.MechanicalEquipment, project.MechanicalEquipmentStyles);
      m_styleCollectionsByEntityType.Add(EntityTypes.PlumbingFixture, project.PlumbingFixtureStyles);
      m_styleCollectionsByEntityType.Add(EntityTypes.DuctAccessory, project.DuctAccessoryStyles);
      m_styleCollectionsByEntityType.Add(EntityTypes.DuctFitting, project.DuctFittingStyles);
      m_styleCollectionsByEntityType.Add(EntityTypes.PipeAccessory, project.PipeAccessoryStyles);
      m_styleCollectionsByEntityType.Add(EntityTypes.PipeFitting, project.PipeFittingStyles);
    }

    public bool Initialize(string pluginFolder)
    {
      m_app = new Renga.Application();
      var ui = m_app.UI;
      var panelExtension = ui.CreateUIPanelExtension();

      var dropDownButton = ui.CreateDropDownButton();
      dropDownButton.ToolTip = "Create Object";

      // Create action for every allowed to creation type
      foreach (var (typeId, typeName) in AllowedToCreateObjectTypes())
      {
        dropDownButton.AddAction(CreateObjectCreationAction(ui, typeId, typeName, pluginFolder));
      }
      panelExtension.AddDropDownButton(dropDownButton);

      ui.AddExtensionToPrimaryPanel(panelExtension);

      return true;
    }

    public void Stop()
    {
      foreach (var eventSource in m_eventSources)
        eventSource.Dispose();

      m_eventSources.Clear();
    }

    private Renga.IAction CreateObjectCreationAction(Renga.IUI ui, Guid typeId, string typeName, string pluginFolder)
    {
      var action = ui.CreateAction();

      action.DisplayName = typeName;

      var events = new Renga.ActionEventSource(action);
      events.Triggered += (s, e) =>
      {
        // Getting the current model
        IModel model = null;
        if (m_app.ActiveView.Type == ViewType.ViewType_View3D || m_app.ActiveView.Type == ViewType.ViewType_Level)
          model = m_app.Project.Model;
        else if (m_app.ActiveView.Type == ViewType.ViewType_Assembly)
        {
          var representedId = (m_app.ActiveView as IModelView).RepresentedEntityId;
          model = m_app.Project.Assemblies.GetById(representedId) as IModel;
        }
        else if (m_app.ActiveView.Type == ViewType.ViewType_Drawing)
        {
          var representedId = (m_app.ActiveView as IModelView).RepresentedEntityId;
          model = m_app.Project.Drawings2.GetById(representedId) as IModel;
        }
        else return;

        var args = model.CreateNewEntityArgs();

        // Setting TypeId of object being created
        args.TypeId = typeId;

        if (m_app.ActiveView.Type == ViewType.ViewType_Drawing)
        {
          // Setting Placement2D of object being created
          var placement = new Placement2D();
          placement.Origin = new Point2D { X = 0, Y = 0 };
          placement.xAxis = new Vector2D { X = 1, Y = 0 };
          args.Placement2D = placement;
        }
        else
        {
          // Setting Placement3D of object being created
          var placement = new Placement3D();
          placement.Origin = new Point3D { X = 0, Y = 0, Z = 0 };
          placement.xAxis = new Vector3D { X = 1, Y = 0, Z = 0 };
          placement.zAxis = new Vector3D { X = 0, Y = 0, Z = 1 };
          args.Placement3D = placement;
        }

        // Set HostObjectId to dependent objects
        if (m_objectsNeedHost.Contains(typeId))
        {
          int[] selectedObjectsIds = (int[])m_app.Selection.GetSelectedObjects();
          if (selectedObjectsIds.Length != 1)
          {
            ui.ShowMessageBox(Renga.MessageIcon.MessageIcon_Warning, "ObjectCreation plugin message", $"You must select one host object to create {typeName} object");
            return;
          }

          int hostObjectId = selectedObjectsIds.First();
          args.HostObjectId = hostObjectId;
        }

        if (m_styleCollectionsByEntityType.Count == 0)
          initStyleCollectionsByEntityType();

        if (m_styleCollectionsByEntityType.ContainsKey(typeId))
        {
          var styleCollection = m_styleCollectionsByEntityType[typeId];
          if (styleCollection.Count > 0)
            args.StyleId = styleCollection.GetByIndex(0).Id;
        }

        // set path to LinkedObjects
        if (typeId == EntityTypes.Model3D)
          args.FilePath = Path.Combine(pluginFolder, "C3D.c3d");

        if (typeId == EntityTypes.Image || typeId == EntityTypes.DrawingImage)
          args.FilePath = Path.Combine(pluginFolder, "cat.jpg");

        if (typeId == EntityTypes.ReferenceDrawing || typeId == EntityTypes.DrawingReferenceDrawing)
          args.FilePath = Path.Combine(pluginFolder, "drawing.dwg");

        if (typeId == EntityTypes.IfcModel)
          args.FilePath = Path.Combine(pluginFolder, "DefaultScalesInProjectTest.ifc");

        var op = m_app.Project.CreateOperationWithUndo(model.Id);
        op.Start();
        var obj = model.CreateObject(args);
        op.Apply();

        if (obj == null)
          ui.ShowMessageBox(Renga.MessageIcon.MessageIcon_Warning, "ObjectCreation plugin message", m_app.LastError);
      };

      m_eventSources.Add(events);

      return action;
    }

    private static Dictionary<Guid, string> AllowedToCreateObjectTypes()
    {
      return new Dictionary<Guid, string>() {
        { EntityTypes.AssemblyInstance, "AssemblyInstance" },
        { EntityTypes.Beam, "Beam" },
        { EntityTypes.Column, "Column" },
        { EntityTypes.Door, "Door" },
        { EntityTypes.DrawingLine, "DrawingLine" },
        { EntityTypes.DrawingPolyline, "DrawingPolyline" },
        { EntityTypes.DrawingImage, "DrawingImage" },
        { EntityTypes.DrawingReferenceDrawing, "DrawingReferenceDrawing" },
        { EntityTypes.DrawingText, "DrawingText" },
        { EntityTypes.Duct, "Duct" },
        { EntityTypes.DuctAccessory, "DuctAccessory" },
        { EntityTypes.DuctFitting, "DuctFitting" },
        { EntityTypes.ElectricalCircuitLine, "ElectricalCircuitLine" },
        { EntityTypes.ElectricDistributionBoard, "ElectricDistributionBoard" },
        { EntityTypes.Element, "Element" },
        { EntityTypes.EmbeddedEntityView, "EmbeddedEntityView" },
        { EntityTypes.EmbeddedLegend, "EmbeddedLegend" },
        { EntityTypes.EmbeddedModelView, "EmbeddedModelView" },
        { EntityTypes.EmbeddedSchedule, "EmbeddedSchedule" },
        { EntityTypes.EmbeddedTable, "EmbeddedTable" },
        { EntityTypes.Equipment, "Equipment" },
        { EntityTypes.Floor, "Floor" },
        { EntityTypes.Hatch, "Hatch" },
        { EntityTypes.Hole, "Hole" },
        { EntityTypes.IfcModel, "IfcModel" },
        { EntityTypes.IsolatedFoundation, "IsolatedFoundation" },
        { EntityTypes.Level, "Level" },
        { EntityTypes.Line3D, "Line3D" },
        { EntityTypes.LightingFixture, "LightingFixture" },
        { EntityTypes.Opening, "Opening" },
        { EntityTypes.Pipe, "Pipe" },
        { EntityTypes.PipeAccessory, "PipeAccessory" },
        { EntityTypes.PipeFitting, "PipeFitting" },
        { EntityTypes.Plate, "Plate" },
        { EntityTypes.PlumbingFixture, "PlumbingFixture" },
        { EntityTypes.Railing, "Railing" },
        { EntityTypes.Ramp, "Ramp" },
        { EntityTypes.Room, "Room" },
        { EntityTypes.Roof, "Roof" },
        { EntityTypes.RoutePoint, "RoutePoint" },
        { EntityTypes.Stair, "Stair" },
        { EntityTypes.ReferenceDrawing, "ReferenceDrawing" },
        { EntityTypes.Image, "Image" },
        { EntityTypes.Model3D, "Model3D" },
        { EntityTypes.MechanicalEquipment, "MechanicalEquipment" },
        { EntityTypes.ModelText, "ModelText" },
        { EntityTypes.Wall, "Wall" },
        { EntityTypes.WallFoundation, "WallFoundation" },
        { EntityTypes.Window, "Window" },
        { EntityTypes.WiringAccessory, "WiringAccessory" },
      };
    }
  }
}
