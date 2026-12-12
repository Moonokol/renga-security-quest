/*  Sample: CustomContextMenus
 *
 *  This sample illustrates how to create custom context menu items
 *  and/or submenus and associate actions with them.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>


class ContextMenuWrapper
{
public:
  ContextMenuWrapper(Renga::IUIPtr pUI, Renga::IContextMenuPtr pContextMenu);

  void Update();

public:
  GUID m_guid;
  Renga::IUIPtr m_pUI;
  Renga::IContextMenuPtr m_pContextMenu;
};

class CustomContextMenusPlugin: public Renga::IPlugin
{
public:
  CustomContextMenusPlugin();
  ~CustomContextMenusPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  std::unique_ptr<Renga::ActionEventSource> m_pShowMessageActionEventSource;
  std::unique_ptr<Renga::ActionEventSource> m_pAddItemActionEventSource;
  std::unique_ptr<ContextMenuWrapper> m_pContextWrapper;
};

EXPORT_PLUGIN(CustomContextMenusPlugin);
