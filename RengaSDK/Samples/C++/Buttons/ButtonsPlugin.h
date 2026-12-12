/*  Sample: ComplexToolButtons
 *
 *  This sample illustrates how to add custom complex tool buttons
 *  to Renga's main toolbar.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/ActionEventSource.hpp>
#include <Renga/IPlugin.h>

#include <list>
#include <memory>
#include <string>


class ComplexToolButtonsPlugin : public Renga::IPlugin
{
public:
  ComplexToolButtonsPlugin();
  ~ComplexToolButtonsPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  Renga::IActionPtr CreateAction(Renga::IUIPtr pUI, const std::wstring& displayName);

  std::list<std::unique_ptr<Renga::ActionEventSource>> m_actionEventSources;
};

EXPORT_PLUGIN(ComplexToolButtonsPlugin);
