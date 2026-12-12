/*  Sample: Rect bounded objects
 *
 *  This sample illustrates how to work with rect bounded objects.
 *
 *  Copyright Renga Software LLC, 2026. All rights reserved.
 */

#pragma once

#import <RengaCOMAPI.tlb>

#include <Renga/ActionEventSource.hpp>
#include <Renga/IPlugin.h>

#include <list>
#include <memory>
#include <string>


class RectBoundedObjectsPlugin : public Renga::IPlugin
{
public:
  RectBoundedObjectsPlugin();
  ~RectBoundedObjectsPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  Renga::IActionPtr createAction(Renga::IUIPtr, const std::wstring&, const std::function<void(Renga::IRectBoundedObjectPtr)>&);
  Renga::IRectBoundedObjectPtr getSelectedRectBoundedObject();
  Renga::IModelPtr getCurrentModel();

  void moveRect(Renga::IRectBoundedObjectPtr);
  void moveContent(Renga::IRectBoundedObjectPtr);
  void fitBoundsToContent(Renga::IRectBoundedObjectPtr);
  void hasContent(Renga::IRectBoundedObjectPtr);

  Renga::IApplicationPtr m_pApp;
  std::list<std::unique_ptr<Renga::ActionEventSource>> m_actionEventSources;
};

EXPORT_PLUGIN(RectBoundedObjectsPlugin);