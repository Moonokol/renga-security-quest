/*  Sample: ComplexToolButtons
 *
 *  This sample illustrates how to add custom complex tool buttons
 *  to Renga's main toolbar.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#include "ButtonsPlugin.h"

#include <Renga/CreateApplication.hpp>


ComplexToolButtonsPlugin::ComplexToolButtonsPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

ComplexToolButtonsPlugin::~ComplexToolButtonsPlugin()
{
  ::CoUninitialize();
}

Renga::IActionPtr ComplexToolButtonsPlugin::CreateAction(Renga::IUIPtr pUI, const std::wstring& displayName)
{
  auto pAction = pUI->CreateAction();
  pAction->PutDisplayName(displayName.c_str());

  auto pActionEventSource = std::make_unique<Renga::ActionEventSource>(pAction);
  pActionEventSource->SubscribeTriggered(
      [text = displayName + L" Handler"]
      { ::MessageBox(nullptr, (LPCWSTR)text.c_str(), (LPCWSTR)L"Plugin message", MB_ICONINFORMATION | MB_OK); });
  m_actionEventSources.push_back(std::move(pActionEventSource));

  return pAction;
}

bool ComplexToolButtonsPlugin::initialize(const wchar_t* pluginDir)
{
  auto pApplication = Renga::CreateApplication();
  if (!pApplication)
    return false;

  if (auto pUI = pApplication->GetUI())
  {
    if (auto pUIPanelExtension = pUI->CreateUIPanelExtension())
    {
      pUIPanelExtension->AddToolButton(CreateAction(pUI, L"SimpleButton"));

      if (auto pDropDownButton = pUI->CreateDropDownButton())
      {
        pDropDownButton->PutToolTip(L"DropDownButton");

        pDropDownButton->AddAction(CreateAction(pUI, L"DropDownButton Action1"));

        pDropDownButton->AddAction(CreateAction(pUI, L"DropDownButton Action2"));

        pDropDownButton->AddAction(CreateAction(pUI, L"DropDownButton Action3"));

        pUIPanelExtension->AddDropDownButton(pDropDownButton);
      }


      if (auto pSplitButton = pUI->CreateSplitButton(CreateAction(pUI, L"SplitButton Default Action")))
      {
        pSplitButton->AddAction(CreateAction(pUI, L"SplitButton Action2"));

        pSplitButton->AddAction(CreateAction(pUI, L"SplitButton Action 3"));

        pUIPanelExtension->AddSplitButton(pSplitButton);
      }

      pUI->AddExtensionToPrimaryPanel(pUIPanelExtension);
      pUI->AddExtensionToActionsPanel(pUIPanelExtension, Renga::ViewType::ViewType_View3D);
    }
  }
  return true;
}

void ComplexToolButtonsPlugin::stop()
{
  m_actionEventSources.clear();
}