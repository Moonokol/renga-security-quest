/*  Sample: Views
 *
 *  This sample illustrates how to work with model object views, set visual style of the model view,
 *  hide model objects of specific type
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>
#include <string>
#include <list>


class ViewsPlugin: public Renga::IPlugin
{
public:
  ViewsPlugin();
  ~ViewsPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  std::list<std::unique_ptr<Renga::ActionEventSource>> m_buttonClickEventSources;
};


EXPORT_PLUGIN(ViewsPlugin);