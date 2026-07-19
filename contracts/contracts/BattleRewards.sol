// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

import {Ownable} from "@openzeppelin/contracts/access/Ownable.sol";
import {RiceToken} from "./RiceToken.sol";

/// @title BattleRewards — claim ng $RICE pagkatapos manalo ng skirmish
/// @dev DEMO-GRADE: may cooldown per wallet pero walang on-chain proof na totoong
///      nanalo ang player (kayang i-claim ng kahit sino once per cooldown).
///      Para sa production: palitan ito ng EIP-712 signed voucher mula sa game
///      server na nag-a-attest sa match result, o server-side mint queue.
contract BattleRewards is Ownable {
    RiceToken public immutable rice;

    uint256 public rewardAmount = 100e18;
    uint256 public cooldown = 1 days;
    mapping(address => uint256) public lastClaim;

    event VictoryClaimed(address indexed player, uint256 amount);

    constructor(address riceAddr) Ownable(msg.sender) {
        rice = RiceToken(riceAddr);
    }

    function claimVictory() external {
        require(block.timestamp - lastClaim[msg.sender] >= cooldown, "BattleRewards: cooldown active");
        lastClaim[msg.sender] = block.timestamp;
        rice.mint(msg.sender, rewardAmount);
        emit VictoryClaimed(msg.sender, rewardAmount);
    }

    function setRewardAmount(uint256 amount) external onlyOwner {
        rewardAmount = amount;
    }

    function setCooldown(uint256 secs) external onlyOwner {
        cooldown = secs;
    }
}
