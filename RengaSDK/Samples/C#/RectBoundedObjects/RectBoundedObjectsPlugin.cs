/*  Sample: Rect bounded objects
 *
 *  This sample illustrates how to work with rect bounded objects.
 *
 *  Copyright Renga Software LLC, 2026. All rights reserved.
 */

using Renga;

namespace RectBoundedObjects
{
  public class RectBoundedObjectsPlugin : Renga.IPlugin
  {
    static readonly int c_delta = 10;

    private Renga.IApplication m_app;
    private readonly List<Renga.ActionEventSource> m_actionEventSources = new List<Renga.ActionEventSource>();

    public bool Initialize(string pluginFolder)
    {
      m_app = new Renga.Application();
      
      var ui = m_app.UI;
      var panelExtension = ui.CreateUIPanelExtension();

      var dropDownButton = ui.CreateDropDownButton();
      dropDownButton.AddAction(CreateAction(ui, "Move rect", moveRect));
      dropDownButton.AddAction(CreateAction(ui, "Move content", moveContent));
      dropDownButton.AddAction(CreateAction(ui, "Fit bounds to content", fitBoundsToContent));
      dropDownButton.AddAction(CreateAction(ui, "Has content", hasContent));

      panelExtension.AddDropDownButton(dropDownButton);
      ui.AddExtensionToPrimaryPanel(panelExtension);

      return true;
    }

    public void Stop()
    {
      foreach (var eventSource in m_actionEventSources)
        eventSource.Dispose();
    }

    private IAction CreateAction(IUI UI, string displayName, Action<IRectBoundedObject> action)
    {
      var rengaAction = UI.CreateAction();
      rengaAction.DisplayName = displayName;

      var actionEventSource = new Renga.ActionEventSource(rengaAction);
      actionEventSource.Triggered += (s, e) => 
      {
        var rectBoundedObject = GetSelectedRectBoundedObject();
        if (rectBoundedObject == null)
          return;
        action(rectBoundedObject);
      };

      m_actionEventSources.Add(actionEventSource);

      return rengaAction;
    }

    IRectBoundedObject GetSelectedRectBoundedObject()
    {
      var selectedIds = (int[])m_app.Selection.GetSelectedObjects();
      if (selectedIds.Length != 1)
      {
        m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Warning, "RectBoundedObjectsPlugin", "You must select only 1 object");
        return null;
      }

      var obj = GetCurrentModel().GetObjects().GetById(selectedIds[0]);
      if (obj is not IRectBoundedObject rectBoundedObject)
      {
        m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Warning, "RectBoundedObjectsPlugin", $"You must select rect bounded object");
        return null;
      }
      return rectBoundedObject;
    }

    private IModel GetCurrentModel()
    {
      if (m_app.ActiveView.Type == ViewType.ViewType_View3D || m_app.ActiveView.Type == ViewType.ViewType_Level)
        return m_app.Project.Model;
      else if (m_app.ActiveView.Type == ViewType.ViewType_Assembly)
      {
        var representedId = (m_app.ActiveView as IModelView).RepresentedEntityId;
        return m_app.Project.Assemblies.GetById(representedId) as IModel;
      }
      else if (m_app.ActiveView.Type == ViewType.ViewType_Drawing)
      {
        var representedId = (m_app.ActiveView as IModelView).RepresentedEntityId;
        return m_app.Project.Drawings2.GetById(representedId) as IModel;
      }
      return null;
    }

    private void moveRect(Renga.IRectBoundedObject rectBoundedObject)
    {
      var rect = rectBoundedObject.BoundRect;
      rect.Left += c_delta;
      rect.Top += c_delta;
      rect.Right += c_delta;
      rect.Bottom += c_delta;

      var op = m_app.Project.StartOperation();
      rectBoundedObject.BoundRect = rect;
      op.Apply();
    }

    private void moveContent(Renga.IRectBoundedObject rectBoundedObject)
    {
      var contentPlacement = rectBoundedObject.GetContentPlacement();
      if (contentPlacement == null)
        return;

      contentPlacement.Move(new Renga.Vector2D{X = c_delta, Y = c_delta});

      var op = m_app.Project.StartOperation();
      rectBoundedObject.SetContentPlacement(contentPlacement);
      op.Apply();
    }

    private void fitBoundsToContent(Renga.IRectBoundedObject rectBoundedObject)
    {
      const int c_inset = 4;

      var op = m_app.Project.StartOperation();
      rectBoundedObject.FitBoundsToContent(c_inset);
      op.Apply();
    }

    private void hasContent(Renga.IRectBoundedObject rectBoundedObject)
    {
      var hasContent = rectBoundedObject.HasContent;

      m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Info, "RectBoundedObjectsPlugin", $"Has content: {hasContent}");
    }
  }
}