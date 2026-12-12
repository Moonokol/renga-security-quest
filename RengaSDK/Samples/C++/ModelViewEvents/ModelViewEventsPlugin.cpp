#include "ModelViewEventsPlugin.h"

#include <Renga/CreateApplication.hpp>

#include <string>

namespace
{
  std::wstring visualStyleToWstr(Renga::VisualStyle visualStyle)
  {
    switch (visualStyle)
    {
    case Renga::VisualStyle_Default:
      return L"Default";
    case Renga::VisualStyle_Wireframe:
      return L"Wireframe";
    case Renga::VisualStyle_Monochrome:
      return L"Monochrome";
    case Renga::VisualStyle_Color:
      return L"Color";
    case Renga::VisualStyle_Textured:
      return L"Textured";
    default:
      return L"None";
    }
  }
}

ModelViewEventsPlugin::ModelViewEventsPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

ModelViewEventsPlugin::~ModelViewEventsPlugin()
{
  ::CoUninitialize();
}

bool ModelViewEventsPlugin::initialize(const wchar_t*)
{
  m_pApp = Renga::CreateApplication();
 
  m_pAppEventSource = std::make_unique<Renga::ApplicationEventSource>(m_pApp);
  m_pAppEventSource->SubscribeActiveViewChanged([this](int id) { onActiveViewChanged(id); });
  m_pAppEventSource->SubscribeBeforeViewClose([this](int id) { onBeforeViewClose(id); });

  return true;
}

void ModelViewEventsPlugin::stop()
{
  m_pAppEventSource.reset();
}

void ModelViewEventsPlugin::onActiveViewChanged(int activatedViewId)
{
  auto pActiveView = m_pApp->ActiveView;
  Renga::IModelViewPtr pModelView;
  pActiveView->QueryInterface(&pModelView);
  if (pModelView)
  {
    if (connectHandlers(pModelView))
    {
      const auto message = L"Handers subscribed to view with " + std::to_wstring(activatedViewId) + L" Id";
      m_pApp->UI->ShowMessageBox(
          Renga::MessageIcon::MessageIcon_Info,
          L"ModelViewEventsPlugin message",
          message.c_str());
    }
  }
}

void ModelViewEventsPlugin::onBeforeViewClose(int closingViewId)
{
  if (m_modelViewEventSources.count(closingViewId) > 0)
  {
    m_modelViewEventSources.erase(closingViewId);
    const auto message = L"Handers unsubscribed from view with " + std::to_wstring(closingViewId) + L" Id";
    m_pApp->UI->ShowMessageBox(Renga::MessageIcon::MessageIcon_Info, L"ModelViewEventsPlugin message", message.c_str());
  }
}

bool ModelViewEventsPlugin::connectHandlers(Renga::IModelViewPtr pModelView)
{
  if (m_modelViewEventSources.count(pModelView->Id) > 0)
    return false;

  auto pModelViewEventSource = std::make_unique<Renga::ModelViewEventSource>(pModelView);

  pModelViewEventSource->SubscribeObjectsVisibilityChanged(
      [this](const SAFEARRAY* showedObjectIds, const SAFEARRAY* hiddenObjectIds)
      { onObjectsVisibilityChanged(showedObjectIds, hiddenObjectIds); });

  pModelViewEventSource->SubscribeObjectsVisualStyleChanged(
      [this](const SAFEARRAY* changedObjectIds, Renga::VisualStyle newVisualStyle)
      { onObjectsVisualStyleChanged(changedObjectIds, newVisualStyle); });

  pModelViewEventSource->SubscribeViewVisualStyleChanged([this](Renga::VisualStyle newVisualStyle)
                                                         { onViewVisualStyleChanged(newVisualStyle); });

  m_modelViewEventSources[pModelView->Id] = std::move(pModelViewEventSource);
}

void ModelViewEventsPlugin::onObjectsVisibilityChanged(
    const SAFEARRAY* showedObjectIds,
    const SAFEARRAY* hiddenObjectIds)
{
  const auto showedObjectCount = showedObjectIds->rgsabound[0].cElements;
  const auto hiddenObjectCount = hiddenObjectIds->rgsabound[0].cElements;
  const auto message =
      L"Showed: " + std::to_wstring(showedObjectCount) + L"\nHidden: " + std::to_wstring(hiddenObjectCount);
  m_pApp->UI->ShowMessageBox(Renga::MessageIcon::MessageIcon_Info, L"ModelViewEventsPlugin message", message.c_str());
}

void ModelViewEventsPlugin::onObjectsVisualStyleChanged(
    const SAFEARRAY* changedObjectIds,
    Renga::VisualStyle newVisualStyle)
{
  const auto changedObjectsCount = changedObjectIds->rgsabound[0].cElements;
  const auto message =
      std::to_wstring(changedObjectsCount) + L" objects change visual style to " + visualStyleToWstr(newVisualStyle);
  m_pApp->UI->ShowMessageBox(Renga::MessageIcon::MessageIcon_Info, L"ModelViewEventsPlugin message", message.c_str());
}

void ModelViewEventsPlugin::onViewVisualStyleChanged(Renga::VisualStyle newVisualStyle)
{
  const auto message = L"View visual style changed to " + visualStyleToWstr(newVisualStyle);
  m_pApp->UI->ShowMessageBox(Renga::MessageIcon::MessageIcon_Info, L"ModelViewEventsPlugin message", message.c_str());
}






