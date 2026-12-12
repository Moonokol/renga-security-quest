/*  Sample: ParagraphNumbering
 *
 *  This sample illustrates how to work with ITextObject.
 *
 *  Copyright Renga Software LLC, 2024. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>
#include <string>


class ParagraphNumberingPlugin : public Renga::IPlugin
{
public:
  ParagraphNumberingPlugin();
  ~ParagraphNumberingPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  Renga::IActionPtr CreateAction(Renga::IUIPtr pUI, Renga::IApplicationPtr application);

  std::unique_ptr<Renga::ActionEventSource> m_numberingParagraphsEventSource;
};

EXPORT_PLUGIN(ParagraphNumberingPlugin);
