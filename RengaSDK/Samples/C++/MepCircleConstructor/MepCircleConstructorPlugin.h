/*  Sample: MepCirclesConstructor
 *
 *  This sample illustrates how to construct mep circles in Renga.
 *
 *  Copyright Renga Software LLC, 2024. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/ActionEventSource.hpp>
#include <Renga/IPlugin.h>

#include <memory>


class MepCircleConstructorPlugin : public Renga::IPlugin
{
public:
  MepCircleConstructorPlugin();
  ~MepCircleConstructorPlugin();

  bool initialize(const wchar_t*) override;
  void stop() override{};

private:
  Renga::IActionPtr CreateAction(Renga::IUIPtr, Renga::IApplicationPtr);

  std::unique_ptr<Renga::ActionEventSource> m_pSource;
};

EXPORT_PLUGIN(MepCircleConstructorPlugin);
