/*  Sample: Object Creation
 *
 *  This sample illustrates how to edit drawing text objects via the Renga API.
 *
 *  Copyright Renga Software LLC, 2025. All rights reserved.
 */

using Renga;

namespace DrawingTextsEditing
{
  public class DrawingTextsEditingPlugin : Renga.IPlugin
  {
    private Renga.IApplication m_app;
    private readonly List<Renga.ActionEventSource> m_eventSources = new List<Renga.ActionEventSource>();

    public bool Initialize(string pluginFolder)
    {
      m_app = new Renga.Application();
      var ui = m_app.UI;
      var panelExtension = ui.CreateUIPanelExtension();

      var dropDownButton = ui.CreateDropDownButton();
      dropDownButton.ToolTip = "DrawingTextsEditingPlugin";

      dropDownButton.AddAction(CreateChangeFontAction(ui, "GOST A"));
      dropDownButton.AddAction(CreateChangeFontAction(ui, "GOST B"));
      dropDownButton.AddAction(CreateReplaceRevitWithRengaAction(ui));

      panelExtension.AddDropDownButton(dropDownButton);

      ui.AddExtensionToPrimaryPanel(panelExtension);

      return true;
    }

    public void Stop()
    {

    }

    public IAction CreateChangeFontAction(IUI ui, string fontFamily)
    {
      var action = ui.CreateAction();
      action.DisplayName = $"Change font family to {fontFamily}";

      var events = new Renga.ActionEventSource(action);
      events.Triggered += (s, e) =>
      {
        var op = m_app.Project.CreateOperation();
        op.Start();

        forEveryDrawingTextDo(drawingText => { changeFontFamilyInObject(drawingText, fontFamily); });

        op.Apply();

      };
      m_eventSources.Add(events);

      return action;
    }

    public IAction CreateReplaceRevitWithRengaAction(IUI ui)
    {
      var action = ui.CreateAction();
      action.DisplayName = "Replace Revit with Renga";

      var events = new Renga.ActionEventSource(action);
      events.Triggered += (s, e) =>
      {
        var op = m_app.Project.CreateOperation();
        op.Start();

        forEveryDrawingTextDo(replaceRevitTextWithRengaText);

        op.Apply();

      };
      m_eventSources.Add(events);

      return action;
    }

    private void forEveryDrawingTextDo(Action<ITextObject> action)
    {
      var drawings = m_app.Project.Drawings2;
      for (int i = 0; i < drawings.Count; i++)
      {
        var drawing = drawings.GetByIndex(i);
        var drawingModel = drawing as IModel;
        var drawingObjects = drawingModel.GetObjects();
        var drawingTexts = collectDrawingTexts(drawingObjects);

        foreach (var drawingText in drawingTexts)
        {
          action(drawingText);
        }
      }
    }

    private List<ITextObject> collectDrawingTexts(Renga.IModelObjectCollection objects)
    {
      var drawingTexts = new List<ITextObject>();
      for (int i = 0; i < objects.Count; ++i)
      {
        var modelObject = objects.GetByIndex(i);
        if (modelObject.ObjectType == EntityTypes.DrawingText)
          drawingTexts.Add(modelObject as ITextObject);
      }
      return drawingTexts;
    }

    private void forEveryTextTokenInTextObjectDo(ITextObject textObject, Func<RichTextToken, RichTextToken> func)
    {
      var textDocument = textObject.GetRichTextDocument();
      for (int paragraphIdx = 0; paragraphIdx < textDocument.ParagraphCount; ++paragraphIdx)
      {
        var paragraph = textDocument.GetParagraph(paragraphIdx);
        var tokenCount = paragraph.TokenCount;
        for (int tokenIdx = 0; tokenIdx < tokenCount; ++tokenIdx)
        {
          var oldToken = paragraph.GetToken(0);
          var newToken = func(oldToken);
          paragraph.AppendToken(newToken);
          paragraph.RemoveToken(0);
        }
      }
    }

    private void changeFontFamilyInObject(ITextObject textObject, string fontFamily)
    {
      forEveryTextTokenInTextObjectDo(textObject, token =>
      {
        token.FontFamily = fontFamily;
        return token;
      });
    }

    private void replaceRevitTextWithRengaText(ITextObject textObject)
    {
      forEveryTextTokenInTextObjectDo(textObject, token =>
      {
        var replacedText = token.Text.Replace("Revit", "Renga", StringComparison.OrdinalIgnoreCase);
        token.Text = replacedText;
        return token;
      });
    }
  }
}