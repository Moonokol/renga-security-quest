/*  Sample: Views
 *
 *  This sample illustrates how to work with model object views, set visual style of the model view,
 *  hide model objects of specific type
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#include "VisualStyleAndVisibilityPlugin.h"

#include <sstream>
#include <vector>

#include <Renga/CreateApplication.hpp>
#include <Renga/EntityTypes.h>

#include <atlsafe.h>


namespace
{
  void setVisualStyle(Renga::IViewPtr pView)
  {
    Renga::IModelViewPtr pModelView;
    pView->QueryInterface(&pModelView);

    if (!pModelView)
      return;

    auto visualStyle = pModelView->GetVisualStyle();
    if (visualStyle != Renga::VisualStyle::VisualStyle_Color)
      visualStyle = Renga::VisualStyle::VisualStyle_Color;
    else
      visualStyle = Renga::VisualStyle::VisualStyle_Monochrome;

    pModelView->PutVisualStyle(visualStyle);
  }

  void hideAllWalls(Renga::IApplicationPtr pApp)
  {
    auto pView = pApp->GetActiveView();

    Renga::IModelViewPtr pModelView;
    pView->QueryInterface(&pModelView);

    if (!pModelView)
      return;

    auto pProject               = pApp->GetProject();
    auto pModel                 = pProject->GetModel();
    auto pModelObjectCollection = pModel->GetObjects();

    std::vector<int> wallObjectIds;
    for (int i = 0; i < pModelObjectCollection->GetCount(); ++i)
    {
      auto pModelObject = pModelObjectCollection->GetByIndex(i);
      if (pModelObject->GetObjectType() == Renga::EntityTypes::Wall)
        wallObjectIds.push_back(pModelObject->GetId());
    }

    CComSafeArray<int> wallObjectIdsSafeArray(static_cast<ULONG>(wallObjectIds.size()));
    for (int i = 0; i < wallObjectIds.size(); i++)
      wallObjectIdsSafeArray.SetAt(i, wallObjectIds[i]);

    pModelView->SetObjectsVisibility(wallObjectIdsSafeArray, FALSE);
  }
}

ViewsPlugin::ViewsPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

ViewsPlugin::~ViewsPlugin()
{
  ::CoUninitialize();
}

bool ViewsPlugin::initialize(const wchar_t* pluginDir)
{
  auto pApplication = Renga::CreateApplication();
  if (!pApplication)
    return false;

  if (auto pUI = pApplication->GetUI())
  {
    if (auto pUIPanelExtension = pUI->CreateUIPanelExtension())
    {
      if (auto pAction = pUI->CreateAction())
      {
        pAction->PutToolTip(L"Set new visual style to the view");
        auto pEventSource = std::make_unique<Renga::ActionEventSource>(pAction);
        pEventSource->SubscribeTriggered(
            [pApplication]
            {
              auto pActiveView = pApplication->ActiveView;
              setVisualStyle(pActiveView);
            });
        m_buttonClickEventSources.push_back(std::move(pEventSource));
        pUIPanelExtension->AddToolButton(pAction);
      }

      if (auto pAction = pUI->CreateAction())
      {
        pAction->PutToolTip(L"Hide all walls");
        auto pEventSource = std::make_unique<Renga::ActionEventSource>(pAction);
        pEventSource->SubscribeTriggered([pApplication] { hideAllWalls(pApplication); });
        m_buttonClickEventSources.push_back(std::move(pEventSource));
        pUIPanelExtension->AddToolButton(pAction);
      }

      pUI->AddExtensionToPrimaryPanel(pUIPanelExtension);
    }
  }
  return true;
}

void ViewsPlugin::stop()
{
  m_buttonClickEventSources.clear();
}