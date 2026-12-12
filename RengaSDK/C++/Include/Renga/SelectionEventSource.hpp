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
  RENGA_DECLARE_SDK_CALLBACK(ModelSelectionChangedCallback, std::function<void()>)

  class SelectionEventSource :
    private detail::EventSource<_ISelectionEvents>,
    private detail::CallbackHolderMixin<ModelSelectionChangedCallback>
  {
  public:
    SelectionEventSource(ISelection* pSelection) : EventSource(pSelection) {}

    int SubscribeModelSelectionChanged(ModelSelectionChangedCallback modelSelectionChangedCallback)
    {
      return subscribe(std::move(modelSelectionChangedCallback));
    }

    void UnsubscribeModelSelectionChanged(int callbackId)
    { 
      unsubscribe<ModelSelectionChangedCallback>(callbackId);
    }

  private:
    // _ISelectionEvents
    HRESULT raw_OnModelSelectionChanged() override
    {
      fire<ModelSelectionChangedCallback>();
      return S_OK;
    }

    // IDispatch
    STDMETHODIMP Invoke(DISPID id, REFIID, LCID, unsigned short, DISPPARAMS*, VARIANT*, EXCEPINFO*, unsigned int*)
        override
    {
      switch (id)
      {
      case 1: // id of OnModelSelectionChanged event
        OnModelSelectionChanged();
        return S_OK;
      }
      return E_NOTIMPL;
    }
  };
}