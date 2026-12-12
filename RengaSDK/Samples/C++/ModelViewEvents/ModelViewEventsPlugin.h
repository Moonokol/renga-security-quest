/*  Sample: Model view events
 *
 *  This sample illustrates how to subscribe and handle model view events.
 *
 *  Copyright Renga Software LLC, 2026. All rights reserved.
 */

#pragma once

#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ApplicationEventSource.hpp>
#include <Renga/ModelViewEventSource.hpp>

#include <memory>
#include <unordered_map>


class ModelViewEventsPlugin : public Renga::IPlugin
{
public:
  ModelViewEventsPlugin();
  ~ModelViewEventsPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  void onActiveViewChanged(int activatedViewId);
  void onBeforeViewClose(int closingViewId);
  bool connectHandlers(Renga::IModelViewPtr);
  void onObjectsVisibilityChanged(const SAFEARRAY*, const SAFEARRAY*);
  void onObjectsVisualStyleChanged(const SAFEARRAY*, Renga::VisualStyle);
  void onViewVisualStyleChanged(Renga::VisualStyle);

  Renga::IApplicationPtr m_pApp;

  std::unique_ptr<Renga::ApplicationEventSource> m_pAppEventSource;
  std::unordered_map<int, std::unique_ptr<Renga::ModelViewEventSource>> m_modelViewEventSources;
};

EXPORT_PLUGIN(ModelViewEventsPlugin);