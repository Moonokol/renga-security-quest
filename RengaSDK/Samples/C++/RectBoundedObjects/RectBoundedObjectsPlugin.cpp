#include "RectBoundedObjectsPlugin.h"

#include <Renga/CreateApplication.hpp>

#include <windows.h>
#include <oleauto.h>


static constexpr auto c_delta = 10;

RectBoundedObjectsPlugin::RectBoundedObjectsPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

RectBoundedObjectsPlugin::~RectBoundedObjectsPlugin()
{
  ::CoUninitialize();
}

bool RectBoundedObjectsPlugin::initialize(const wchar_t* pluginDir)
{
  m_pApp = Renga::CreateApplication();
  
  auto pUI               = m_pApp->UI;
  auto pUIPanelExtension = pUI->CreateUIPanelExtension();

  auto pDropDownButton = pUI->CreateDropDownButton();
  pDropDownButton->AddAction(createAction(pUI, L"Move rect",             [this](auto obj) { moveRect(obj); }));
  pDropDownButton->AddAction(createAction(pUI, L"Move content",          [this](auto obj) { moveContent(obj); }));
  pDropDownButton->AddAction(createAction(pUI, L"Fit bounds to content", [this](auto obj) { fitBoundsToContent(obj); }));
  pDropDownButton->AddAction(createAction(pUI, L"Has content",           [this](auto obj) { hasContent(obj); }));

  pUIPanelExtension->AddDropDownButton(pDropDownButton);
  pUI->AddExtensionToPrimaryPanel(pUIPanelExtension);
  return true;
}

void RectBoundedObjectsPlugin::stop()
{
  m_actionEventSources.clear();
}

Renga::IActionPtr RectBoundedObjectsPlugin::createAction(
    Renga::IUIPtr pUI,
    const std::wstring& displayName,
    const std::function<void(Renga::IRectBoundedObjectPtr)>& action)
{
  auto pAction         = pUI->CreateAction();
  pAction->DisplayName = displayName.c_str();

  auto pActionEventSource = std::make_unique<Renga::ActionEventSource>(pAction);
  pActionEventSource->SubscribeTriggered(
      [this, action]
      {
        auto pRectBoundedObject = getSelectedRectBoundedObject();
        if (!pRectBoundedObject)
          return;
        action(pRectBoundedObject);
      });

  m_actionEventSources.push_back(std::move(pActionEventSource));

  return pAction;
}

Renga::IRectBoundedObjectPtr RectBoundedObjectsPlugin::getSelectedRectBoundedObject()
{
  auto pSelectedObjectIds = m_pApp->Selection->GetSelectedObjects();
  if (pSelectedObjectIds->rgsabound[0].cElements != 1)
  {
    m_pApp->UI->ShowMessageBox(
        Renga::MessageIcon::MessageIcon_Warning,
        L"RectBoundedObjectsPlugin",
        L"You must select only 1 object");
    return nullptr;
  }
  
  LONG firstIndex = 0;
  HRESULT hr      = SafeArrayGetLBound(pSelectedObjectIds, 1, &firstIndex);
  int selectedId  = 0;
  hr              = SafeArrayGetElement(pSelectedObjectIds, &firstIndex, &selectedId);

  auto object             = getCurrentModel()->GetObjects()->GetById(selectedId);
  auto pRectBoundedObject = Renga::IRectBoundedObjectPtr{};
  object->QueryInterface(&pRectBoundedObject);

  if (pRectBoundedObject == nullptr)
  {
    m_pApp->UI->ShowMessageBox(
        Renga::MessageIcon::MessageIcon_Warning,
        L"RectBoundedObjectsPlugin",
        L"You must select rect bounded object");
    return nullptr;
  }

  return pRectBoundedObject;
}

Renga::IModelPtr RectBoundedObjectsPlugin::getCurrentModel()
{
  auto pActiveView = m_pApp->ActiveView;

  if (pActiveView->Type == Renga::ViewType::ViewType_View3D || pActiveView->Type == Renga::ViewType::ViewType_Level)
    return m_pApp->Project->Model;

  auto getModel = [&](Renga::IEntityCollectionPtr pCollection)
  {
    auto pModelView = Renga::IModelViewPtr{};
    pActiveView->QueryInterface(&pModelView);
    auto representedEntityId = pModelView->RepresentedEntityId;

    auto pEntity = pCollection->GetById(representedEntityId);
    auto pModel  = Renga::IModelPtr{};
    pEntity->QueryInterface(&pModel);
    return pModel;
  };

  if (pActiveView->Type == Renga::ViewType::ViewType_Assembly)
    return getModel(m_pApp->Project->Assemblies);
  else if (pActiveView->Type == Renga::ViewType::ViewType_Drawing)
    return getModel(m_pApp->Project->Drawings2);
}

void RectBoundedObjectsPlugin::moveRect(Renga::IRectBoundedObjectPtr pRectBoundedObject)
{
  auto rect = pRectBoundedObject->BoundRect;
  rect.Left += c_delta;
  rect.Top += c_delta;
  rect.Right += c_delta;
  rect.Bottom += c_delta;

  auto pOp                      = m_pApp->Project->StartOperation();
  pRectBoundedObject->BoundRect = rect;
  pOp->Apply();
}

void RectBoundedObjectsPlugin::moveContent(Renga::IRectBoundedObjectPtr pRectBoundedObject)
{
  auto pContentPlacement = pRectBoundedObject->GetContentPlacement();
  if (!pContentPlacement)
    return;

  pContentPlacement->Move(Renga::Vector2D{.X = c_delta, .Y = c_delta});

  auto pOp = m_pApp->Project->StartOperation();
  pRectBoundedObject->SetContentPlacement(pContentPlacement);
  pOp->Apply();
}

void RectBoundedObjectsPlugin::fitBoundsToContent(Renga::IRectBoundedObjectPtr pRectBoundedObject)
{
  constexpr auto c_inset = 4;

  auto pOp = m_pApp->Project->StartOperation();
  pRectBoundedObject->FitBoundsToContent(c_inset);
  pOp->Apply();
}

void RectBoundedObjectsPlugin::hasContent(Renga::IRectBoundedObjectPtr pRectBoundedObject)
{
  const auto hasContent = pRectBoundedObject->HasContent;

  const auto message = std::wstring{L"Has content: "} + (hasContent == VARIANT_TRUE ? L"yes" : L"no");
  m_pApp->UI->ShowMessageBox(Renga::MessageIcon::MessageIcon_Warning, L"RectBoundedObjectsPlugin", message.c_str());
}
