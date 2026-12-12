/*  Sample: Object Deletion
 *
 *  This sample illustrates how to delete objects via the Renga API.
 *
 *  Copyright Renga Software LLC, 2025. All rights reserved.
 */

using Renga;
using System.Collections.Generic;

namespace ObjectDeletionPlugin
{
  public class ObjectDeletionPlugin : Renga.IPlugin
  {
    private Renga.IApplication m_app;
    private readonly List<Renga.ActionEventSource> m_eventSources = new List<Renga.ActionEventSource>();

    public bool Initialize(string pluginFolder)
    {
      m_app = new Renga.Application();
      var ui = m_app.UI;
      var panelExtension = ui.CreateUIPanelExtension();

      panelExtension.AddToolButton(DeleteAction(ui));

      ui.AddExtensionToPrimaryPanel(panelExtension);

      return true;
    }

    public void Stop()
    {
      foreach (var eventSource in m_eventSources)
        eventSource.Dispose();

      m_eventSources.Clear();
    }

    private Renga.IAction DeleteAction(Renga.IUI ui)
    {
      var action = ui.CreateAction();
      action.DisplayName = "Delete object";

      var events = new Renga.ActionEventSource(action);
      events.Triggered += (s, e) =>
      {
        var selectedIds = (int[])m_app.Selection.GetSelectedObjects();
        if (selectedIds.Length != 1)
        {
          ui.ShowMessageBox(MessageIcon.MessageIcon_Warning, "ObjectDeletionPlugin", "You must select only 1 object");
          return;
        }

        var selectedId = selectedIds[0];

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

        var op = m_app.Project.CreateOperationWithUndo(model.Id);
        op.Start();
        model.DeleteObjectById(selectedId);
        op.Apply();

        if (m_app.HasLastError)
        {
          ui.ShowMessageBox(MessageIcon.MessageIcon_Warning, "ObjectDeletionPlugin", m_app.LastError);
          m_app.LastError = null;
        }
      };

      m_eventSources.Add(events);
      return action;
    }
  }
}