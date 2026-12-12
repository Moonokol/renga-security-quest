/*
 * This file is part of Renga COM SDK.
 *
 * Copyright Renga Software LLC, 2026. All rights reserved.
 *
 * RENGA SOFTWARE LLC PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
 * RENGA SOFTWARE LLC DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
 * UNINTERRUPTED OR ERROR FREE.
 */

#pragma once

#include "CallbackHolderMixin.hpp"
#include "EventSource.hpp"

#include <functional>


namespace Renga
{
  RENGA_DECLARE_SDK_CALLBACK(TriggeredCallback, std::function<void()>)
  RENGA_DECLARE_SDK_CALLBACK(ToggledCallback, std::function<void(bool)>)

  class ActionEventSource :
    private detail::EventSource<_IActionEvents>,
    private detail::CallbackHolderMixin<TriggeredCallback, ToggledCallback>
  {
  public:
    ActionEventSource(IAction* pAction) : EventSource(pAction) {}

    int SubscribeTriggered(TriggeredCallback triggeredCallback) { return subscribe(std::move(triggeredCallback)); }

    void UnsubscribeTriggered(int callbackId) { unsubscribe<TriggeredCallback>(callbackId); }

    int SubscribeToggled(ToggledCallback toggledCallback) { return subscribe(std::move(toggledCallback)); }

    void UnsubscribeToggled(int callbackId) { unsubscribe<ToggledCallback>(callbackId); }

  private:
    // _IActionEvents
    HRESULT raw_OnTriggered() override
    {
      fire<TriggeredCallback>();
      return S_OK;
    }

    HRESULT raw_OnToggled(VARIANT_BOOL checked) override
    {
      fire<ToggledCallback>(checked != VARIANT_FALSE);
      return S_OK;
    }

    // IDispatch
    STDMETHODIMP Invoke(
        DISPID id,
        REFIID,
        LCID,
        unsigned short,
        DISPPARAMS* params,
        VARIANT*,
        EXCEPINFO*,
        unsigned int*) override
    {
      switch (id)
      {
      case 1: // id of OnTriggered event
        OnTriggered();
        return S_OK;
      case 2: // id of OnToggled event
        OnToggled(params->rgvarg[0].boolVal);
        return S_OK;
      }
      return E_NOTIMPL;
    }
  };
}