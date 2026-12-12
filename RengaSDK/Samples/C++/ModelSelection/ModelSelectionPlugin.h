/*  Sample: Model Selection
 *
 *  This sample illustrates how to work with the selection mechanism of Renga API.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#pragma once 
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>
#include <Renga/SelectionEventSource.hpp>

#include <memory>
#include <string>


class ModelSelectionPlugin: public Renga::IPlugin
{
public:
  ModelSelectionPlugin();
  ~ModelSelectionPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  std::unique_ptr<Renga::SelectionEventSource> m_pModelSelectionChangedEventSource;
  std::unique_ptr<Renga::ActionEventSource> m_pShowSelectedObjectsButtonClickEventSource;
  std::unique_ptr<Renga::ActionEventSource> m_pSelectWallsButtonClickEventSource;
};


EXPORT_PLUGIN(ModelSelectionPlugin);