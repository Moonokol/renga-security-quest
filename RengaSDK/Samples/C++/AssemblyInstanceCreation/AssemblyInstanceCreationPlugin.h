/*  Sample: AssemblyInstanceCreation
 *
 *  This sample illustrates how to create a complex assembly style and apply it to an assembly instance.
 *
 *  Copyright Renga Software LLC, 2025. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>
#include <list>


class AssemblyInstanceCreationPlugin : public Renga::IPlugin
{
public:
  AssemblyInstanceCreationPlugin();
  ~AssemblyInstanceCreationPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  Renga::IActionPtr CreateAction(Renga::IUIPtr pUI, Renga::IApplicationPtr pApplication);

  std::unique_ptr<Renga::ActionEventSource> m_pActionEventSource;
};

EXPORT_PLUGIN(AssemblyInstanceCreationPlugin);
