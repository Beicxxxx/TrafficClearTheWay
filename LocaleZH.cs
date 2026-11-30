using System.Collections.Generic;
using Colossal;

namespace ClearTheWay
{
    // Simplified Chinese (zh-HANS) strings, translated from the en-US source.
    public class LocaleZH : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleZH(Setting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "交通：让出通道" },
                { m_Setting.GetOptionTabLocaleID(Setting.kSection), "主要" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kBehaviorGroup), "行为" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.Enabled)), "启用 mod" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.Enabled)), "总开关。车流会为鸣笛亮灯的车辆让出应急通道，事故不再导致排队车辆凭空消失，事故车辆会被正常清理拖走。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CorridorDistance)), "让道距离（米）" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CorridorDistance)), "车辆在应急车辆前方多远开始靠边让行。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SqueezePastBlockers)), "从停靠车辆旁挤过" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SqueezePastBlockers)), "应急车辆可以小心地从已靠边停下的车辆旁通过，而不是在后面等待。如果经常看到车辆穿模，请关闭。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ClearParallelLanes)), "清空待选车道" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ClearParallelLanes)), "在多车道道路上，应急车辆可能选择的所有车道上的车辆也都会靠边让行。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.OvertakeStuckTraffic)), "借用相邻车道超越" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.OvertakeStuckTraffic)), "被堵住的应急车辆会换到空闲的相邻车道绕过车队，即使之后需要并回。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ForceGreenLights)), "应急通道绿灯" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ForceGreenLights)), "应急车辆行驶路线上的信号灯切换为绿灯，让等红灯的车辆可以穿过路口让出道路。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.UseOncomingLane)), "借用对向车道" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.UseOncomingLane)), "被堵住的应急车辆在对向车流有空隙时越过中线、从对向车道超越车队；没有空隙时骑着中线行驶。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ClearRoundaboutInner)), "环岛内清空外侧车道" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ClearRoundaboutInner)), "在多车道环岛中让道规则相反：不是在中间让出空隙，而是所有车辆向内侧车道靠拢，保持最外侧车道畅通，让应急车辆无阻绕行。单车道环岛不受影响。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.StopPedestrians)), "行人在路边等候" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.StopPedestrians)), "鸣笛亮灯的车辆接近时，准备过人行横道的行人会等待，而不是走到它前面。已在人行横道上的行人继续前行，使道路尽快清空。原版只会在红灯时让行人停下，从不为应急车辆停。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.AssistTowTrucks)), "清障车优先" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.AssistTowTrucks)), "让清障车尽快到达事故现场的一系列措施：派出最近的可用车辆（附近没有时从拖车站派拖车）；直接前往现场而不是先完成道路维修任务；车流为其让道；亮起黄色警示灯；被堵 30 秒后强制将信号灯切绿并设法穿过拥堵。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.UnblockRecoveryVehicles)), "解救被卡住的清障车" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.UnblockRecoveryVehicles)), "最后手段：清障车在前往事故途中停滞数分钟时，移除正前方挡路的那一辆车（连同挂车），让车队重新移动。只移除这一辆，绝不移除应急车、清障车或事故车，且仅在确实死锁时执行。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.PreventAccidentDespawn)), "事故后方车辆不消失" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.PreventAccidentDespawn)), "在事故车辆后方排队的车辆会等待清理完成，而不是被游戏的拥堵清理机制直接删除。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ClearWrecksAside)), "将事故车移到单条车道" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ClearWrecksAside)), "事故发生几秒后，已停稳的事故车会被移到所在一侧的最外侧车道，至少保留一条车道可通行。车流会排队挤过，而不会因为道路完全堵死、无路可走而被游戏删除。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CrossMedians)), "可避让到电车轨道和绿化带" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CrossMedians)), "让道时车辆除了靠向本车道边缘，还可以驶上旁边的电车轨道、草地、中央分隔带或路边停车带。电车轨道仅在没有电车时使用，绝不会使用站台、路缘和人行道。对窄路最有帮助，因为在车道内避让根本留不出空隙。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.TowDepot)), "拖车站建筑" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.TowDepot)), "在建造菜单中加入拖车站（复制自道路养护站，只负责清理事故车辆）。它的车辆从不做道路维修或除雪，因此会直奔事故现场。载入游戏时生效。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.TowWrecks)), "将事故车拖回车站" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.TowWrecks)), "清障车到达事故车旁时，会挂上事故车并拖回车站，而不是像原版那样就地“修复”后凭空消失。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.TowTruckPrefab)), "专用拖车" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.TowTruckPrefab)), "注册一种专用拖车（复制自道路养护车，只负责车辆清障，具备牵引能力），拖车站会派出它而不是原版养护车。开启后只有这种拖车会把事故车拖走，普通养护车按原版方式清理。载入游戏时生效。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.VerboseLogging)), "详细日志" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.VerboseLogging)), "定期将诊断信息写入 Logs/ClearTheWay.log。仅在排查问题时开启。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.WatchVehicle)), "监视车辆（编号）" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.WatchVehicle)), "调试辅助：粘贴单辆车的编号（日志中 veh=/blocker=/car= 后的数字），每秒多次输出其完整状态。留空或填 0 关闭。需要开启详细日志。" },

                { m_Setting.GetOptionTabLocaleID(Setting.kPerfSection), "性能" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kPerfGroup), "性能测量" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileAllOn)), "全部开启" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileAllOn)), "开启所有环节的测量。mod 会每 300 个模拟帧向 Logs/ClearTheWay.log 写入 [perf] 行（total / calls / avgCall / maxCall / perTick）。同时测量全部环节开销最大；想要干净的数据请单独测量。下一帧生效，每次更改都会连同帧号记录。开发辅助功能，正常游戏请保持关闭。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileAllOff)), "全部关闭" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileAllOff)), "关闭所有环节的测量，此时测量不产生任何开销。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowProfiledPasses)), "显示单项环节（已开启 {0}/{1}）" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowProfiledPasses)), "显示单项环节列表以便逐个开关。隐藏列表不会停止测量，标签中的数字表示已开启的环节数。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileMainSystem)), "主让道环节" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileMainSystem)), "只测量此环节。日志名称：[perf] ClearTheWaySystem。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfilePostSystem)), "第二环节（速度/转向）" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfilePostSystem)), "只测量此环节。日志名称：[perf] ClearTheWayPostSystem。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfilePathEndGuard)), "路径终点保护" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfilePathEndGuard)), "只测量此环节。日志名称：[perf] PathEndGuardSystem。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfilePedestrians)), "行人等候" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfilePedestrians)), "只测量此环节。日志名称：[perf] Pedestrians。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileEmergencyEscalation)), "升级处理链" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileEmergencyEscalation)), "只测量此环节。日志名称：[perf] EmergencyEscalation。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileCorridorBuilder)), "通道构建" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileCorridorBuilder)), "只测量此环节。日志名称：[perf] CorridorBuilder。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileLaneChange)), "变道" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileLaneChange)), "只测量此环节。日志名称：[perf] LaneChange。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfilePushVehicles)), "车辆靠边" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfilePushVehicles)), "只测量此环节。日志名称：[perf] TrafficShaper.PullCarsAside。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileDesperateBehaviour)), "对向车道状态机" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileDesperateBehaviour)), "只测量此环节。日志名称：[perf] DesperateBehaviour。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileArrivalAssist)), "到达辅助" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileArrivalAssist)), "只测量此环节。日志名称：[perf] ArrivalAssist。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileAccidentGuard)), "事故环节" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileAccidentGuard)), "只测量此环节。日志名称：[perf] AccidentGuard（及 .Lifetime/.ClearAside/.Sweep/.Protect）。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileRecoveryAssist)), "清障车辅助" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileRecoveryAssist)), "只测量此环节。日志名称：[perf] RecoveryAssist。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileTowCoupling)), "拖挂" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileTowCoupling)), "只测量此环节。日志名称：[perf] TowCoupling。" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ProfileJobSync)), "等待游戏作业" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ProfileJobSync)), "测量 mod 在读写某个组件类型前等待游戏自身作业的时间，每种类型一行。日志名称：[perf] JobSync.<type>。该时间也计入最先访问该类型的环节。" },

                { "Assets.NAME[Abschleppfahrzeugdepot]", "拖车站" },
                { "Assets.DESCRIPTION[Abschleppfahrzeugdepot]", "派出只负责清理事故车辆的拖车，因此到达很快。由 Clear the Way mod 添加。" },
                { "Assets.NAME[Abschleppwagen]", "拖车" },
                { "Assets.DESCRIPTION[Abschleppwagen]", "清理并拖走事故车辆，不做道路维修或除雪。由 Clear the Way mod 添加。" },
            };
        }

        public void Unload()
        {
        }
    }
}
