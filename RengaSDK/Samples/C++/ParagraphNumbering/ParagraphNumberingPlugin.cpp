/*  Sample: ParagraphNumbering
 *
 *  This sample illustrates how to work with ITextObject.
 *
 *  Copyright Renga Software LLC, 2024. All rights reserved.
 */

#include "ParagraphNumberingPlugin.h"

#include <Renga/CreateApplication.hpp>

#include <atlsafe.h>
#include <string>
#include <tuple>


namespace
{
  namespace
  {
    BSTR concat(BSTR strLeft, BSTR strRight)
    {
      CComBSTR dd(strLeft);
      std::ignore = dd.AppendBSTR(strRight);

      return dd.Detach();
    }
  }

  void numberParagraphs(Renga::IApplicationPtr pApp)
  {
    CComSafeArray<int> selectedObjects = pApp->Selection->GetSelectedObjects();

    auto project = pApp->GetProject();
    auto model   = project->GetModel();
    auto objects = model->GetObjects();

    for (auto objIndex = ULONG{0}; objIndex < selectedObjects.GetCount(); ++objIndex)
    {
      const auto id = selectedObjects.GetAt(objIndex);
      auto obj      = objects->GetById(id);

      Renga::ITextObjectPtr pTextObj;
      obj->QueryInterface(&pTextObj);

      if (!pTextObj)
        continue;

      auto pDocument = pTextObj->GetRichTextDocument();

      auto operation = project->CreateOperation();
      operation->Start();

      for (auto pIndex = 0; pIndex < pDocument->GetParagraphCount(); ++pIndex)
      {
        auto pParagraph = pDocument->GetParagraph(pIndex);

        auto token = pParagraph->GetToken(0);

        auto value  = std::to_wstring(pIndex + 1) + L". ";
        auto number = ::SysAllocString(value.data());

        token.Text = concat(number, token.Text);

        pParagraph->PrependToken(token);
        pParagraph->RemoveToken(1);

        ::SysFreeString(number);
      }
      operation->Apply();
    }
  }
}

ParagraphNumberingPlugin::ParagraphNumberingPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

ParagraphNumberingPlugin::~ParagraphNumberingPlugin()
{
  ::CoUninitialize();
}

Renga::IActionPtr ParagraphNumberingPlugin::CreateAction(
    Renga::IUIPtr pUI,
    Renga::IApplicationPtr application)
{
  auto pAction = pUI->CreateAction();

  m_numberingParagraphsEventSource = std::make_unique<Renga::ActionEventSource>(pAction);
  m_numberingParagraphsEventSource->SubscribeTriggered([application] { numberParagraphs(application); });

  return pAction;
}

bool ParagraphNumberingPlugin::initialize(const wchar_t*)
{
  auto pApplication = Renga::CreateApplication();
  if (!pApplication)
    return false;

  if (auto pUI = pApplication->GetUI())
  {
    if (auto pUIPanelExtension = pUI->CreateUIPanelExtension())
    {
      pUIPanelExtension->AddToolButton(CreateAction(pUI, pApplication));
      pUI->AddExtensionToActionsPanel(pUIPanelExtension, Renga::ViewType::ViewType_View3D);
    }
  }
  return true;
}

void ParagraphNumberingPlugin::stop()
{
  m_numberingParagraphsEventSource.reset();
}
