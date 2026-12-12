/*  Sample: Placement Editing
 *
 *  This sample illustrates how to edit placement of objects from Renga API.
 *
 *  Copyright Renga Software LLC, 2024. All rights reserved.
 */

using Renga;


namespace PlacementEditing
{
  public class PlacementEditingPlugin : Renga.IPlugin
  {
    private Renga.IApplication m_app;
    private readonly List<Renga.ActionEventSource> m_eventSources = new List<Renga.ActionEventSource>();

    public bool Initialize(string pluginFolder)
    {
      m_app = new Renga.Application();
      var ui = m_app.UI;

      AddView3DExtension(ui);
      AddDrawingExtension(ui);

      return true;
    }

    public void Stop()
    {
      foreach (var eventSource in m_eventSources)
        eventSource.Dispose();

      m_eventSources.Clear();
    }

    private void AddView3DExtension(Renga.IUI ui)
    {
      var panelExtension = ui.CreateUIPanelExtension();

      var moveFactor = 1000;
      var angle = 30.0;

      panelExtension.AddToolButton2(
        CreateToolButtonForView3D(ui, "X+" + moveFactor, (IPlacement3D placement) =>
        {
          placement.Move(createVector3D(moveFactor, 0, 0));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForView3D(ui, "X-" + moveFactor, (IPlacement3D placement) =>
        {
          placement.Move(createVector3D(-moveFactor, 0, 0));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForView3D(ui, "Y+" + moveFactor, (IPlacement3D placement) =>
        {
          placement.Move(createVector3D(0, moveFactor, 0));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForView3D(ui, "Y-" + moveFactor, (IPlacement3D placement) =>
        {
          placement.Move(createVector3D(0, -moveFactor, 0));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForView3D(ui, "Z+" + moveFactor, (IPlacement3D placement) =>
        {
          placement.Move(createVector3D(0, 0, moveFactor));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForView3D(ui, "Z-" + moveFactor, (IPlacement3D placement) =>
        {
          placement.Move(createVector3D(0, 0, -moveFactor));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForView3D(ui, "Rotate around X by " + angle, (IPlacement3D placement) =>
        {
          placement.Rotate2(placement.Origin, placement.AxisX, (Math.PI / 180) * angle);
          return placement;
        }));

      panelExtension.AddToolButton2(
       CreateToolButtonForView3D(ui, "Rotate around Y by " + angle, (IPlacement3D placement) =>
       {
         placement.Rotate2(placement.Origin, placement.AxisY, (Math.PI / 180) * angle);
         return placement;
       }));

      panelExtension.AddToolButton2(
       CreateToolButtonForView3D(ui, "Rotate around Z by " + angle, (IPlacement3D placement) =>
       {
         placement.Rotate2(placement.Origin, placement.AxisZ, (Math.PI / 180) * angle);
         return placement;
       }));

      ui.AddExtensionToActionsPanel(panelExtension, Renga.ViewType.ViewType_View3D);
    }

    private void AddDrawingExtension(Renga.IUI ui)
    {
      var panelExtension = ui.CreateUIPanelExtension();

      var moveFactor = 10;
      var angle = 30.0;

      panelExtension.AddToolButton2(
        CreateToolButtonForDrawingView(ui, "X+" + moveFactor, (IPlacement2D placement) =>
        {
          placement.Move(createVector2D(moveFactor, 0));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForDrawingView(ui, "X-" + moveFactor, (IPlacement2D placement) =>
        {
          placement.Move(createVector2D(-moveFactor, 0));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForDrawingView(ui, "Y+" + moveFactor, (IPlacement2D placement) =>
        {
          placement.Move(createVector2D(0, moveFactor));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForDrawingView(ui, "Y-" + moveFactor, (IPlacement2D placement) =>
        {
          placement.Move(createVector2D(0, -moveFactor));
          return placement;
        }));

      panelExtension.AddToolButton2(
        CreateToolButtonForDrawingView(ui, "Rotate by " + angle, (IPlacement2D placement) =>
        {
          placement.Rotate(placement.Origin, (Math.PI / 180) * angle);
          return placement;
        }));

      ui.AddExtensionToActionsPanel(panelExtension, Renga.ViewType.ViewType_Drawing);
    }

    private Renga.IToolButton CreateToolButtonForView3D(Renga.IUI ui, string displayName, Func<IPlacement3D, IPlacement3D> func)
    {
      var toolButton = ui.CreateToolButton();
      var action = ui.CreateAction();
      action.DisplayName = displayName;
      toolButton.Action = action;
      toolButton.TextVisible = true;

      var events = new Renga.ActionEventSource(action);
      events.Triggered += (s, e) =>
      {
        var selectedObjectsIds = (int[])m_app.Selection.GetSelectedObjects();
        if (selectedObjectsIds.Length > 1)
          return;

        var id = selectedObjectsIds.ElementAt(0);
        var levelObject = m_app.Project.Model.GetObjects().GetById(id) as Renga.ILevelObject;
        if (levelObject == null)
          return;

        var op = m_app.Project.StartOperation();
        var placement = levelObject.GetPlacement();
        placement = func(placement);
        levelObject.SetPlacement(placement);
        op.Apply();
      };

      m_eventSources.Add(events);

      return toolButton;
    }

    private Renga.IToolButton CreateToolButtonForDrawingView(Renga.IUI ui, string displayName, Func<IPlacement2D, IPlacement2D> func)
    {
      var toolButton = ui.CreateToolButton();
      var action = ui.CreateAction();
      action.DisplayName = displayName;
      toolButton.Action = action;
      toolButton.TextVisible = true;

      var events = new Renga.ActionEventSource(action);
      events.Triggered += (s, e) =>
      {
        var selectedObjectsIds = (int[])m_app.Selection.GetSelectedObjects();
        if (selectedObjectsIds.Length > 1)
          return;

        var id = selectedObjectsIds.ElementAt(0);

        var drawingId = (m_app.ActiveView as IModelView).RepresentedEntityId;
        var drawingModel = m_app.Project.Drawings2.GetById(drawingId) as IModel;

        var placement2DObject = drawingModel.GetObjects().GetById(id) as Renga.IPlacement2DObject;
        if (placement2DObject == null)
          return;

        var op = m_app.Project.StartOperation();
        var placement = placement2DObject.GetPlacement();
        placement = func(placement);
        placement2DObject.SetPlacement(placement);
        op.Apply();
      };

      m_eventSources.Add(events);

      return toolButton;
    }

    static private Vector3D createVector3D(double x, double y, double z)
    {
      var vector = new Renga.Vector3D();
      vector.X = x;
      vector.Y = y;
      vector.Z = z;
      return vector;
    }

    static private Vector2D createVector2D(double x, double y)
    {
      var vector = new Renga.Vector2D();
      vector.X = x;
      vector.Y = y;
      return vector;
    }
  }
}