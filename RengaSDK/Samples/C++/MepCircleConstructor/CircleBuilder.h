/*  Sample: MepCirclesConstructor
 *
 *  This sample illustrates how to construct mep circles in Renga.
 *
 *  Copyright Renga Software LLC, 2024. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include "Node.h"

#include <optional>
#include <string>
#include <variant>


namespace
{
  struct RoutePart
  {
    RouteId routeId;
    double begin;
    double end;
  };
}

namespace circle_builder
{
  using Segment = std::variant<DeviceId, RoutePart>;

  void OnTriggered(Renga::IApplicationPtr);

  std::wstring nodeInfo(const Node&);
  std::wstring segmentInfo(const Segment& segment);

  std::optional<Segment> getRouteSegmentBetween(Renga::IApplicationPtr, const Node&, const Node&);
}
