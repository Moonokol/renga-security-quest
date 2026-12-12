/*
 * This file is part of Renga COM SDK.
 *
 * Copyright Renga Software LLC, 2018. All rights reserved.
 *
 * RENGA SOFTWARE LLC PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
 * RENGA SOFTWARE LLC DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
 * UNINTERRUPTED OR ERROR FREE.
 */

#pragma once


namespace Renga
{
  inline
  Renga::IApplicationPtr CreateApplication(DWORD clsctx = CLSCTX_INPROC_SERVER)
  {
    Renga::IApplicationPtr pApplication;
    pApplication.CreateInstance(__uuidof(Renga::Application), NULL, clsctx);
    return pApplication;
  }
}
